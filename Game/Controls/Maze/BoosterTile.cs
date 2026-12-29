using Engine;

namespace Game.Controls.Maze;

internal sealed class BoosterTile : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward { get; }
    public override bool CanWalkLeft => false;

    public override bool CanEnter => true;
    public override bool HasSpecial => true;

    public bool BoosterAvailable { get; private set; } = true;
    
    public BoosterTile(Direction direction, bool forward) : base(direction, forward ? Assets.Maze.Booster.Open : Assets.Maze.Booster.Closed)
    {
        CanWalkForward = forward;
    }

    protected override void OnSpecial()
    {
        BoosterAvailable = false;
        Console.WriteLine("TODO: Consume Booster");
    }
}