using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;

namespace Game.Controls.Maze;

internal sealed class MapTile : Tile
{
    private readonly bool _forward;

    public override bool CanWalkRight => false;
    public override bool CanWalkForward => _forward;
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => true;

    public MapTile(Direction direction, bool forward) : base(direction)
    {
        _forward = forward;
        Background = new ImageBrush(new BitmapImage(new Uri(CanWalkForward ? @"F:\IdeaProjects\Rider\LCIG\Game\Assets\Rooms\Blank\Open.png" : @"F:\IdeaProjects\Rider\LCIG\Game\Assets\Rooms\Blank\DeadEnd.png")));
    }

    protected override void OnSpecial()
    {
        Console.WriteLine("TODO: Add discovered tiles to map");
    }
}