namespace Game.Controls.Maze;

internal sealed class ActivatorTile : Tile
{
    private readonly bool _forward;
    private readonly DoorTile _door;

    public override bool CanWalkRight => false;
    public override bool CanWalkForward => _forward;
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => true;

    public bool IsSwitchOn => _door.DoorOpen;

    public ActivatorTile(bool forward, DoorTile door)
    {
        _forward = forward;
        _door = door;
        _door.RegisterSwitch();
    }

    protected override void OnSpecial() => FlipSwitch();
    public void FlipSwitch()
    {
        _door.DoorOpen = !_door.DoorOpen;
        _door.UpdateButtonVisibilities();
    }
}