using Engine;

namespace Game.ViewModels;

/// <summary>
/// Holder of properties related to the current state of the program. This includes lifecycle management as well as the
/// managing game related values.
/// </summary>
internal static class GameState
{
    public static readonly ObservedProperty<Stage> CurrentStage = new(Stage.PreBoot);

    public static string? CrashMsg
    {
        get;
        set
        {
            field = value;
            if (field is not null) CurrentStage.Value = Stage.Crash;
        }
    }

    public static void SubmitException(Exception ex)
    {
        CrashMsg = $"Uncaught Exception: {ex.Message}\n{ex.StackTrace}";
    }
    
    public enum Stage
    {
        PreBoot = 0,
        Booting,
        Setup,
        MainMenu,
        Intro,
        Maze,
        Outro,
        Shutdown,
        Crash,
        Off
    }
}