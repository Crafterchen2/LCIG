namespace Game.Controls.Maze;

internal sealed class EntryTile : Tile
{
    public override bool CanWalkRight => false;
    public override bool CanWalkForward => true;
    public override bool CanWalkLeft => false;
    
    public override bool CanEnter => false;
    public override bool HasSpecial => false;
}