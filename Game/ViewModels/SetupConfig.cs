using Engine;

namespace Game.ViewModels;

internal static class SetupConfig
{
    public static readonly ObservedProperty<bool> Fullscreen = new(false);
    public static readonly ObservedProperty<CamPos> CameraPosition = new(CamPos.BelowChat);
    public static readonly ObservedProperty<ChatPos> ChatPosition = new(ChatPos.Right);
    public static readonly ObservedProperty<bool> UseIntegratedChat = new(true);
    
    public enum CamPos { BelowChat, AboveChat, Collapsed }
    public enum ChatPos { Right, Left, Collapsed }
}