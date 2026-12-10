using System.Windows.Controls;

namespace Game.Controls.Maze;

internal abstract class MazeFloor : UserControl
{
    public abstract int Columns { get; }
    public abstract int Rows { get; }
}