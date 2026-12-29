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
    public static readonly ObservedProperty<MazeCoord> MazeXyd = new(new MazeCoord(0,2,Direction.North)); 

    public static readonly ObservedProperty<Tile[ /* MazeX */, /* MazeY */]> Maze;

    static GameState()
    {
        var defMaze = new Tile[1, 3];
        defMaze[0, 0] = new ExitTile();
        defMaze[0, 1] = new CorridorTile(Direction.North, CorridorTile.Block.Left, CorridorTile.Block.Right);
        defMaze[0, 2] = new EntryTile();
        Maze = new ObservedProperty<Tile[,]>(defMaze, GameRunning);
    }
    
    public static int MazeWidth => Maze.Value.GetLength(0);
    public static int MazeHeight => Maze.Value.GetLength(1);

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

    public record MazeCoord(int X, int Y, Direction D);
}