using Engine;

namespace Game.Controls.Maze;

internal sealed class EntryTile() : Tile(Direction.North, Assets.Maze.Entry)
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => true;
    public override bool CanWalkLeft => false;
    
    public override bool CanEnter => true;
    public override bool HasSpecial => false;
}