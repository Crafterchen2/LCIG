namespace Game.Controls.Maze;

internal sealed class CorridorTile(CorridorTile.Block block1 = CorridorTile.Block.Free, CorridorTile.Block block2 = CorridorTile.Block.Free) : Tile
{
    public override bool CanWalkRight => block1 is not Block.Right && block2 is not Block.Right;
    public override bool CanWalkForward => block1 is not Block.Forward && block2 is not Block.Forward;
    public override bool CanWalkLeft => block1 is not Block.Left && block2 is not Block.Left;

    public override bool CanEnter => true;
    public override bool HasSpecial => false;

    // Use enum instead of bool per direction to enforce that at least on direction is free by design.
    public enum Block { Free, Right, Forward, Left }
}