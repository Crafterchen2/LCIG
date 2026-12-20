using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Engine;
using Game.Controls.Maze;
using Game.ViewModels;

namespace Game.Controls;

internal class GameScene : Scene
{
    public const int CellSize = 256;
    private readonly CellZoomView _zoom = new() { CellSize = CellSize }; 
    
    public GameScene()
    {
        GameState.Maze.KeepUpdated(MazeChanged);
        GameState.MazeXyd.KeepUpdated(xyd => _zoom.AnimateShift(xyd.Y, xyd.X, CellZoomView.GetAngleFromDirection(xyd.D, 0)));
        Floor = new Decorator
        {
            Child = _zoom,
            ClipToBounds = true
        };
        //Floor = _zoom;
        Children.Add(new ModelVisual3D { Content = new AmbientLight(Colors.White) });
        //AnimateRotation(PartyTurn);
    }

    private void MazeChanged(Tile[,] maze)
    {
        var columns = GameState.MazeWidth;
        var rows = GameState.MazeHeight;
        var g = new UniformGrid();
        {
            g.Columns = columns;
            g.Rows = rows;
            g.Width = columns * CellSize;
            g.Height = rows * CellSize;
            for (var y = 0; y < rows; y++)
            {
                for (var x = 0; x < columns; x++)
                {
                    g.Children.Add(GameState.Maze.Value[x, y]);
                }
            }
        }
        //Floor = g;
        //return;
        _zoom.Columns = columns;
        _zoom.Rows = rows;
        _zoom.Column = GameState.MazeXyd.Value.X;
        _zoom.Row = GameState.MazeXyd.Value.Y;
        _zoom.Angle = 0;
        _zoom.Child = g;
        Console.WriteLine($"{columns}x{rows} {_zoom.Column}:{_zoom.Row}");
    }
}