using StoneForge;
using SpottersCompass.Config;
using SpottersCompass.Hooks;
using SpottersCompass.Localization;

namespace SpottersCompass;

public sealed class ModEntry : IStoneMod, ITickable
{
    private SpottingLogHook? _spottingLogHook;
    private InterruptionSpeechHook? _interruptionSpeechHook;

    public void Load(ModContext context)
    {
        var localizer = new CompassLocalizer(context);
        var config = new ModConfig(context.Settings, localizer);
        _spottingLogHook = new SpottingLogHook(context, config, localizer);
        _interruptionSpeechHook = new InterruptionSpeechHook(context, config, localizer);

        context.Log($"Loaded {context.Manifest.Name} {context.Manifest.Version} (tag: {ModConstants.ModTag}).");
    }

    public void Tick(double deltaTime)
    {
        _interruptionSpeechHook?.Tick(deltaTime);
    }

    public void Unload()
    {
        _spottingLogHook?.Reset();
        _interruptionSpeechHook?.Reset();
        _spottingLogHook = null;
        _interruptionSpeechHook = null;
    }
}
