using Engine;

namespace Game.ViewModels;

internal static class SetupConfig
{
    public static readonly ObservedProperty<bool> Fullscreen = new(false);
}