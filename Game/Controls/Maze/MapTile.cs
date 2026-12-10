namespace Game.Controls.Maze;

internal sealed class MapTile(bool forward) : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => forward;
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => true;

    protected override void OnSpecial()
    {
        Console.WriteLine("TODO: Add discovered tiles to map");
    }
}