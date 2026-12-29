using System.Windows.Controls;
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

    public bool DisplayInverted { get; }
    public bool IsSwitchOn => DisplayInverted ^ _door.DoorOpen;
    
    private readonly DoorTile _door;

    public ActivatorTile(Direction direction, bool forward, bool displayInverted, DoorTile door) : base(direction, forward ? Assets.Maze.Activator.Open : Assets.Maze.Activator.Closed)
    {
        CanWalkForward = forward;
        DisplayInverted = displayInverted;
        _door = door;
        _door.RegisterSwitch();
    }

    protected override void OnSpecial() => FlipSwitch();
    public void FlipSwitch()
    {
        _door.DoorOpen = !_door.DoorOpen;
        SpecialButtonContent = new Image { Source = (IsSwitchOn ? Assets.Maze.Activator.On : Assets.Maze.Activator.Off).GetData<BitmapImage>() };
    }
}