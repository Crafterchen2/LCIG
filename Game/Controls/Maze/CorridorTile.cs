using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;

namespace Game.Controls.Maze;

internal sealed class CorridorTile : Tile
{
    public override bool CanWalkRight => _block1 is not Block.Right && _block2 is not Block.Right;
    public override bool CanWalkForward => _block1 is not Block.Forward && _block2 is not Block.Forward;
    public override bool CanWalkLeft => _block1 is not Block.Left && _block2 is not Block.Left;

    public override bool CanEnter => true;
    public override bool HasSpecial => false;
    
    private readonly Block _block1;
    private readonly Block _block2;

    public CorridorTile(Direction direction, Block block1 = Block.Free, Block block2 = Block.Free) : base(direction)
    {
        _block1 = block1;
        _block2 = block2;
        var path = new StringBuilder(@"F:\IdeaProjects\Rider\LCIG\Game\Assets\Corridors\");
        path.Append(CanWalkLeft ? 'L' : 'B');
        path.Append(CanWalkForward ? 'F' : 'B');
        path.Append(CanWalkRight ? 'R' : 'B');
        path.Append(".png");
        Background = new ImageBrush(new BitmapImage(new Uri(path.ToString())));
    }

    // Use enum instead of bool per direction to enforce that at least on direction is free by design.
    public enum Block { Free, Right, Forward, Left }
}