using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;

namespace Game.Controls.Maze;

internal sealed class ActivatorTile : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward { get; }
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => true;

    public bool IsSwitchOn => _door.DoorOpen;
    
    private readonly DoorTile _door;

    public ActivatorTile(Direction direction, bool forward, DoorTile door) : base(direction)
    {
        CanWalkForward = forward;
        _door = door;
        _door.RegisterSwitch();
        Background = new ImageBrush(new BitmapImage(new Uri(CanWalkForward ? @"F:\IdeaProjects\Rider\LCIG\Game\Assets\Rooms\Blank\Open.png" : @"F:\IdeaProjects\Rider\LCIG\Game\Assets\Rooms\Blank\DeadEnd.png")));
    }

    protected override void OnSpecial() => FlipSwitch();
    public void FlipSwitch()
    {
        _door.DoorOpen = !_door.DoorOpen;
        _door.UpdateButtons();
    }
}