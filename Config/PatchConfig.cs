#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using SpottersCompass.Localization;

namespace SpottersCompass.Config;

// Pure-BCL flat JSON object parser (no Newtonsoft.Json or System.Text.Json dependency,
// because MSLE's UtilsPacker only passes ModShardLauncher, UndertaleModLib, and core BCL DLLs to Roslyn).
internal static class SimpleJsonParser
{
    public static Dictionary<string, string> ParseFlatObject(string json)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
            return result;

        int i = 0;
        int len = json.Length;
        SkipWhitespace(json, ref i, len);
        if (i >= len || json[i] != '{')
            throw new FormatException("[SpCo] Expected '{' at start of JSON object.");
        i++;

        while (true)
        {
            SkipWhitespace(json, ref i, len);
            if (i >= len)
                throw new FormatException("[SpCo] Unterminated JSON object.");
            if (json[i] == '}')
                break;

            string key = ReadString(json, ref i, len);
            SkipWhitespace(json, ref i, len);
            if (i >= len || json[i] != ':')
                throw new FormatException($"[SpCo] Expected ':' after key '{key}'.");
            i++;

            SkipWhitespace(json, ref i, len);
            string value = ReadPrimitiveAsString(json, ref i, len);
            result[key] = value;

            SkipWhitespace(json, ref i, len);
            if (i < len && json[i] == ',')
            {
                i++;
                continue;
            }
            if (i < len && json[i] == '}')
                break;

            throw new FormatException($"[SpCo] Expected ',' or '}}' after value for key '{key}'.");
        }

        return result;
    }

    private static void SkipWhitespace(string s, ref int i, int len)
    {
        while (i < len && char.IsWhiteSpace(s[i]))
            i++;
    }

    private static string ReadString(string s, ref int i, int len)
    {
        if (i >= len || s[i] != '"')
            throw new FormatException($"[SpCo] Expected '\"' at index {i}.");
        i++;

        var sb = new StringBuilder();
        while (i < len)
        {
            char c = s[i++];
            if (c == '"')
                return sb.ToString();
            if (c == '\\')
            {
                if (i >= len)
                    throw new FormatException("[SpCo] Unterminated escape sequence in JSON string.");
                char esc = s[i++];
                switch (esc)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > len)
                            throw new FormatException("[SpCo] Incomplete \\u escape in JSON string.");
                        int codePoint = int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        sb.Append((char)codePoint);
                        i += 4;
                        break;
                    default:
                        sb.Append(esc);
                        break;
                }
            }
            else
            {
                sb.Append(c);
            }
        }

        throw new FormatException("[SpCo] Unterminated JSON string.");
    }

    private static string ReadPrimitiveAsString(string s, ref int i, int len)
    {
        if (i >= len)
            throw new FormatException("[SpCo] Unexpected end of JSON value.");

        if (s[i] == '"')
            return ReadString(s, ref i, len);

        int start = i;
        while (i < len && s[i] != ',' && s[i] != '}' && !char.IsWhiteSpace(s[i]))
            i++;
        return s.Substring(start, i - start);
    }
}

internal sealed class PatchConfig
{
    public int DefaultBarkMode { get; set; } = 0;
    public int DefaultLogMode { get; set; } = 0;
    public double FollowUpDelaySeconds { get; set; } = 1.6;
    public string SettingsIniFile { get; set; } = "spco_settings.ini";
    public string SettingsIniSection { get; set; } = "SpottersCompass";

    public static PatchConfig Load(string? overrideRootDir)
    {
        string json = EmbeddedJsonPayloads.DefaultConfigJson;
        if (!string.IsNullOrEmpty(overrideRootDir))
        {
            string overridePath = Path.Combine(overrideRootDir, "Config", "spco_config.json");
            if (File.Exists(overridePath))
            {
                try
                {
                    json = File.ReadAllText(overridePath);
                }
                catch
                {
                    // Fall back to embedded config JSON if override file cannot be read.
                }
            }
        }

        var raw = SimpleJsonParser.ParseFlatObject(json);
        var parsed = new PatchConfig();

        if (raw.TryGetValue("defaultBarkMode", out string? barkStr) && int.TryParse(barkStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int barkVal))
            parsed.DefaultBarkMode = barkVal;
        if (raw.TryGetValue("defaultLogMode", out string? logStr) && int.TryParse(logStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int logVal))
            parsed.DefaultLogMode = logVal;
        if (raw.TryGetValue("followUpDelaySeconds", out string? delayStr) && double.TryParse(delayStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double delayVal))
            parsed.FollowUpDelaySeconds = delayVal;
        if (raw.TryGetValue("settingsIniFile", out string? iniFile) && !string.IsNullOrWhiteSpace(iniFile))
            parsed.SettingsIniFile = iniFile;
        if (raw.TryGetValue("settingsIniSection", out string? iniSection) && !string.IsNullOrWhiteSpace(iniSection))
            parsed.SettingsIniSection = iniSection;

        if (parsed.DefaultBarkMode < 0 || parsed.DefaultBarkMode > 3)
            parsed.DefaultBarkMode = 0;
        if (parsed.DefaultLogMode < 0 || parsed.DefaultLogMode > 1)
            parsed.DefaultLogMode = 0;
        if (parsed.FollowUpDelaySeconds <= 0.0 || double.IsNaN(parsed.FollowUpDelaySeconds) || double.IsInfinity(parsed.FollowUpDelaySeconds))
            parsed.FollowUpDelaySeconds = 1.6;

        return parsed;
    }

    public string ApplyTemplate(string gmlCode)
    {
        return gmlCode
            .Replace("__SPCO_DEFAULT_BARK_MODE__", DefaultBarkMode.ToString(CultureInfo.InvariantCulture))
            .Replace("__SPCO_DEFAULT_LOG_MODE__", DefaultLogMode.ToString(CultureInfo.InvariantCulture))
            .Replace("__SPCO_FOLLOWUP_DELAY__", FollowUpDelaySeconds.ToString("0.###", CultureInfo.InvariantCulture))
            .Replace("__SPCO_INI_FILE__", ToGmlStringLiteral(SettingsIniFile))
            .Replace("__SPCO_INI_SECTION__", ToGmlStringLiteral(SettingsIniSection));
    }

    private static string ToGmlStringLiteral(string value)
    {
        string escaped = value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\r", string.Empty)
            .Replace("\n", string.Empty);
        return "\"" + escaped + "\"";
    }
}

internal sealed class LocalizationBundle
{
    private readonly Dictionary<string, Dictionary<string, string>> _byLocale;

    private LocalizationBundle(Dictionary<string, Dictionary<string, string>> byLocale)
    {
        _byLocale = byLocale;
    }

    public static LocalizationBundle Load(string? overrideRootDir)
    {
        var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        foreach (string locale in ModConstants.StoneshardLocaleOrder)
        {
            string? json = null;
            if (!string.IsNullOrEmpty(overrideRootDir))
            {
                string overridePath = Path.Combine(overrideRootDir, "Localization", locale + ".json");
                if (File.Exists(overridePath))
                {
                    try
                    {
                        json = File.ReadAllText(overridePath);
                    }
                    catch
                    {
                        // Fall back to embedded locale JSON if override file cannot be read.
                    }
                }
            }

            if (json == null && EmbeddedJsonPayloads.LocaleJson.TryGetValue(locale, out string? embedded))
            {
                json = embedded;
            }

            Dictionary<string, string> parsed = json != null
                ? SimpleJsonParser.ParseFlatObject(json)
                : new Dictionary<string, string>(StringComparer.Ordinal);
            result[locale] = parsed;
        }

        return new LocalizationBundle(result);
    }

    public string BuildTableRow(string key, Func<string, string>? transformValue = null)
    {
        var cells = new string[ModConstants.ExpectedTableColumns];
        cells[0] = SanitizeTableCell(key);

        for (int i = 0; i < ModConstants.StoneshardLocaleOrder.Length; i++)
        {
            string locale = ModConstants.StoneshardLocaleOrder[i];
            string raw = GetValueWithFallback(locale, key);
            string formatted = transformValue != null ? transformValue(raw) : raw;
            cells[i + 1] = SanitizeTableCell(formatted);
        }

        // Exact vanilla format: 13 columns separated by ';' plus trailing ';' (13 semicolons total).
        return string.Join(";", cells) + ";";
    }

    private string GetValueWithFallback(string locale, string key)
    {
        if (_byLocale.TryGetValue(locale, out Dictionary<string, string>? dict)
            && dict.TryGetValue(key, out string? val)
            && !string.IsNullOrEmpty(val))
        {
            return val;
        }

        if (_byLocale.TryGetValue("en-US", out Dictionary<string, string>? enDict)
            && enDict.TryGetValue(key, out string? enVal)
            && !string.IsNullOrEmpty(enVal))
        {
            return enVal;
        }

        return key;
    }

    private static string SanitizeTableCell(string value)
    {
        return value
            .Replace("\r", string.Empty)
            .Replace("\n", "#")
            .Replace(";", ",");
    }
}
