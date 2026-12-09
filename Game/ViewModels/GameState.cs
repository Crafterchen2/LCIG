using Engine;

namespace Game.ViewModels;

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
        Boss,
        Outro,
        Shutdown,
        Crash,
        Off
    }

    extension(Stage s)
    {
        /// <summary>
        /// State Machine. Represents the different stages of the entire Application.
        /// </summary>
        /// <returns>The next stage.</returns>
        public Stage Next() => s switch
        {
            Stage.PreBoot => Stage.Booting,
            Stage.Booting => Stage.Setup,
            Stage.Setup => Stage.MainMenu,
            Stage.MainMenu => Stage.Intro,
            Stage.Intro => Stage.Maze,
            Stage.Maze => Stage.Boss,
            Stage.Boss => Stage.Outro,
            Stage.Outro => Stage.MainMenu,
            Stage.Shutdown => Stage.Off,
            Stage.Crash => Stage.Off,
            Stage.Off => Stage.Off,
            _ => Stage.Crash
        };
    }
}