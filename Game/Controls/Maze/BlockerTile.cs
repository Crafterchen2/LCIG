using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;

namespace Game.Controls.Maze;

internal sealed class BlockerTile : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => false;
    public override bool CanWalkLeft => false;
    
    public override bool CanEnter => false;
    public override bool HasSpecial => false;

    public BlockerTile() : base(Direction.North) 
    {
        Background = new ImageBrush(new BitmapImage(new Uri(@"F:\IdeaProjects\Rider\LCIG\Game\Assets\Rooms\Blocker.png")));
    }
}