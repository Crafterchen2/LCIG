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
            SpecialButtonContent = new Image { Source = (field ? Assets.Maze.Door.Open : Assets.Maze.Door.Closed).GetData<BitmapImage>() };
            UpdateButtons();
        }
    }

    public DoorTile(Direction direction, bool doorOpen) : base(direction, Assets.Maze.Corridor.BFB)
    {
        DoorOpen = doorOpen;
    }

    public void RegisterSwitch() => HasSwitch = true;
}