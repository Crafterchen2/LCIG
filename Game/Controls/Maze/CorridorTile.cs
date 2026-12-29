using Engine;

namespace Game.Controls.Maze;

internal sealed class CorridorTile : Tile
{
    public override bool CanWalkRight => _block1 is not Block.Right && _block2 is not Block.Right;
    public override bool CanWalkForward => _block1 is not Block.Forward && _block2 is not Block.Forward;
    public override bool CanWalkLeft => _block1 is not Block.Left && _block2 is not Block.Left;

    public override bool CanEnter => true;
    public override bool HasSpecial => false;
    
    private readonly Block _block1;
    private readonly Block _block2;

    public CorridorTile(Direction direction, Block block1 = Block.Free, Block block2 = Block.Free) : base(direction, GetAsset(block1, block2))
    {
        _block1 = block1;
        _block2 = block2;
    }

    private static Asset GetAsset(Block block1, Block block2)
    {
        // id = [Left is free | Forward is free | Right is free]
        var id = block1 is not Block.Right && block2 is not Block.Right ? 0b001 : 0b000;
        id |= block1 is not Block.Forward && block2 is not Block.Forward ? 0b010 : 0b000;
        id |= block1 is not Block.Left && block2 is not Block.Left ? 0b100 : 0b000;
        Console.WriteLine($"{block1} + {block2} = 0b{id:b3}");
        return id switch
        {
            0b001 => Assets.Maze.Corridor.BBR,
            0b010 => Assets.Maze.Corridor.BFB,
            0b011 => Assets.Maze.Corridor.BFR,
            0b100 => Assets.Maze.Corridor.LBB,
            0b101 => Assets.Maze.Corridor.LBR,
            0b110 => Assets.Maze.Corridor.LFB,
            0b111 => Assets.Maze.Corridor.LFR,
            _ => Assets.Void
        };
    }

    // Use enum instead of bool per direction to enforce that at least on direction is free by design.
    public enum Block { Free, Right, Forward, Left }
}