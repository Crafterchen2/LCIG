using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;

namespace Game.Controls.Maze;

internal sealed class DoorTile : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => DoorOpen;
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => false;

    public bool HasSwitch { get; private set; }

    public bool DoorOpen
    {
        get;
        set
        {
            field = value;
            SpecialButtonContent = new Image
            {
                Source = new BitmapImage(new Uri(
                    field
                    ? @"F:\IdeaProjects\Rider\LCIG\Game\Assets\Sprites\Door\Open.png"
                    : @"F:\IdeaProjects\Rider\LCIG\Game\Assets\Sprites\Door\Closed.png"))
            };
        }
    }

    public DoorTile(Direction direction, bool doorOpen) : base(direction)
    {
        DoorOpen = doorOpen;
        Background = new ImageBrush(new BitmapImage(new Uri(@"F:\IdeaProjects\Rider\LCIG\Game\Assets\Corridors\BFB.png")));
    }

    public void RegisterSwitch() => HasSwitch = true;
}