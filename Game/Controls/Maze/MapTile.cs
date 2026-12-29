using Engine;

namespace Game.Controls.Maze;

internal sealed class MapTile : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward { get; }
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => true;

    public MapTile(Direction direction, bool forward) : base(direction, forward ? Assets.Maze.Map.Open : Assets.Maze.Map.Closed)
    {
        CanWalkForward = forward;
    }

    protected override void OnSpecial()
    {
        Console.WriteLine("TODO: Add discovered tiles to map");
    }
}