namespace Game.Controls.Maze;

internal sealed class DoorTile(bool doorOpen) : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => DoorOpen;
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => false;

    public bool HasSwitch { get; private set; }

    public bool DoorOpen { get; set; } = doorOpen;

    public void RegisterSwitch() => HasSwitch = true;
}