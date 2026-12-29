using Engine;

namespace Game.Controls.Maze;

internal sealed class BlockerTile() : Tile(Direction.North, Assets.Maze.Blocker)
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => false;
    public override bool CanWalkLeft => false;
    
    public override bool CanEnter => false;
    public override bool HasSpecial => false;
}