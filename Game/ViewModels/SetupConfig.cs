using Engine;

namespace Game.ViewModels;

internal static class SetupConfig
{
    internal static readonly ObservedProperty<bool> Fullscreen = new(false);
}