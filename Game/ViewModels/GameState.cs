using Engine;
using Game.Controls.Maze;

namespace Game.ViewModels;

/// <summary>
/// Holder of properties related to the current state of the program. This includes lifecycle management as well as the
/// managing game related values.
/// </summary>
internal static class GameState
{
    public static readonly ObservedProperty<Stage> CurrentStage = new(Stage.PreBoot);
    public static readonly ObservedBoolProperty GameRunning = new(false);
    public static readonly ObservedProperty<int> MazeX = new(0);
    public static readonly ObservedProperty<int> MazeY = new(0);
    
    public static readonly ObservedProperty<int> MazeWidth;
    public static readonly ObservedProperty<int> MazeHeight;
    public static readonly ObservedProperty<Tile[ /* MazeX */, /* MazeY */]> Maze;

    static GameState()
    {
        const int w = 1;
        const int h = 3;
        var defMaze = new Tile[w, h];
        defMaze[0, 0] = new EntryTile();
        defMaze[0, 1] = new CorridorTile(CorridorTile.Block.Left, CorridorTile.Block.Right);
        defMaze[0, 2] = new ExitTile();
        Maze = new ObservedProperty<Tile[,]>(defMaze, GameRunning);
        MazeWidth = new ObservedProperty<int>(w, GameRunning);
        MazeHeight = new ObservedProperty<int>(h, GameRunning);
    }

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