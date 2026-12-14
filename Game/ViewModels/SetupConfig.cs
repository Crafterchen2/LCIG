using Engine;

namespace Game.ViewModels;

/// <summary>
/// Holder of properties related to the configuration of the program. This includes options set via settings as well as
/// feature toggles.
/// </summary>
internal static class SetupConfig
{
    public static readonly ObservedBoolProperty Fullscreen = new(false);
    public static readonly ObservedProperty<CamPos> CameraPosition = new(CamPos.BelowChat);
    public static readonly ObservedProperty<ChatPos> ChatPosition = new(ChatPos.Right);
    public static readonly ObservedBoolProperty UseIntegratedChat = new(true);
    public static readonly ObservedProperty<MazeGenerator> MazeGenMethod = new(MazeGenerator.Hardcode, GameState.GameRunning);
    
    public enum CamPos { BelowChat, AboveChat, Collapsed }
    public enum ChatPos { Right, Left, Collapsed }
    public enum MazeGenerator { Hardcode }
}