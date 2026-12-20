using System.Diagnostics.Contracts;
using System.Numerics;

namespace Engine;

public enum Direction
{
    North,
    East,
    South,
    West,
    Forward,
    Right,
    Backward,
    Left
}

public static class DirectionExtension
{
    extension(Direction d)
    {
        [Pure] public bool IsAbsolute => d is Direction.North or Direction.East or Direction.South or Direction.West;
        [Pure] public bool IsRelative => d is Direction.Forward or Direction.Right or Direction.Backward or Direction.Left;
        [Pure] public bool IsVertical => d is Direction.North or Direction.South or Direction.Forward or Direction.Backward;
        [Pure] public bool IsHorizontal => d is Direction.East or Direction.West or Direction.Right or Direction.Left;

        [Pure] public Direction Clockwise() => d switch
        {
            Direction.North => Direction.East,
            Direction.East => Direction.South,
            Direction.South => Direction.West,
            Direction.West => Direction.North,
            Direction.Forward => Direction.Right,
            Direction.Right => Direction.Backward,
            Direction.Backward => Direction.Left,
            Direction.Left => Direction.Forward,
            _ => throw new ArgumentOutOfRangeException()
        };

        [Pure] public Direction AntiClockwise() => d switch
        {
            Direction.North => Direction.West,
            Direction.East => Direction.North,
            Direction.South => Direction.East,
            Direction.West => Direction.South,
            Direction.Forward => Direction.Left,
            Direction.Right => Direction.Forward,
            Direction.Backward => Direction.Right,
            Direction.Left => Direction.Backward,
            _ => throw new ArgumentOutOfRangeException()
        };

        [Pure] public Direction Opposite() => d switch
        {
            Direction.North => Direction.South,
            Direction.East => Direction.West,
            Direction.South => Direction.North,
            Direction.West => Direction.East,
            Direction.Forward => Direction.Backward,
            Direction.Right => Direction.Left,
            Direction.Backward => Direction.Forward,
            Direction.Left => Direction.Right,
            _ => throw new ArgumentOutOfRangeException()
        };

        [Pure] public Direction Clockwise(int nTimes) => (nTimes % 4) switch
        {
            1 or -3 => d.Clockwise(),
            2 or -2 => d.Opposite(),
            3 or -1 => d.AntiClockwise(),
            _ => d
        };

        [Pure] public Direction AntiClockwise(int nTimes) => (nTimes % 4) switch
        {
            1 or -3 => d.AntiClockwise(),
            2 or -2 => d.Opposite(),
            3 or -1 => d.Clockwise(),
            _ => d
        };

        [Pure] public Direction Resolve(Direction relativeTo = Direction.North) => d switch
        {
            Direction.North => Direction.North,
            Direction.East => Direction.East,
            Direction.South => Direction.South,
            Direction.West => Direction.West,
            Direction.Forward => relativeTo.IsRelative ? d : relativeTo,
            Direction.Right => relativeTo.IsRelative ? d : relativeTo.Clockwise(),
            Direction.Backward => relativeTo.IsRelative ? d : relativeTo.Opposite(),
            Direction.Left => relativeTo.IsRelative ? d : relativeTo.AntiClockwise(),
            _ => throw new ArgumentOutOfRangeException()
        };

        [Pure] public int ClockwiseDelta(Direction relativeTo) => d switch
        {
            Direction.North or Direction.Forward => relativeTo switch
            {
                Direction.North or Direction.Forward => 0,
                Direction.East or Direction.Right => 1,
                Direction.South or Direction.Backward => 2,
                Direction.West or Direction.Left => -1,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            Direction.East or Direction.Right => relativeTo switch
            {
                Direction.North or Direction.Forward => -1,
                Direction.East or Direction.Right => 0,
                Direction.South or Direction.Backward => 1,
                Direction.West or Direction.Left => 2,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            Direction.South or Direction.Backward => relativeTo switch
            {
                Direction.North or Direction.Forward => 2,
                Direction.East or Direction.Right => -1,
                Direction.South or Direction.Backward => 0,
                Direction.West or Direction.Left => 1,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            Direction.West or Direction.Left => relativeTo switch
            {
                Direction.North or Direction.Forward => 1,
                Direction.East or Direction.Right => 2,
                Direction.South or Direction.Backward => -1,
                Direction.West or Direction.Left => 0,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            _ => throw new ArgumentOutOfRangeException()
        };

        [Pure] public int AntiClockwiseDelta(Direction relativeTo) => d switch
        {
            Direction.North or Direction.Forward => relativeTo switch
            {
                Direction.North or Direction.Forward => 0,
                Direction.East or Direction.Right => -1,
                Direction.South or Direction.Backward => 2,
                Direction.West or Direction.Left => 1,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            Direction.East or Direction.Right => relativeTo switch
            {
                Direction.North or Direction.Forward => 1,
                Direction.East or Direction.Right => 0,
                Direction.South or Direction.Backward => -1,
                Direction.West or Direction.Left => 2,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            Direction.South or Direction.Backward => relativeTo switch
            {
                Direction.North or Direction.Forward => 2,
                Direction.East or Direction.Right => 1,
                Direction.South or Direction.Backward => 0,
                Direction.West or Direction.Left => -1,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            Direction.West or Direction.Left => relativeTo switch
            {
                Direction.North or Direction.Forward => -1,
                Direction.East or Direction.Right => 2,
                Direction.South or Direction.Backward => 1,
                Direction.West or Direction.Left => 0,
                _ => throw new ArgumentOutOfRangeException(nameof(relativeTo))
            },
            _ => throw new ArgumentOutOfRangeException()
        };

        [Pure] public T TranslateHorizontalDelta<T>(T delta) where T : ISignedNumber<T> => d switch
        {
            Direction.North or Direction.South or Direction.Forward or Direction.Backward => T.Zero,
            Direction.East or Direction.Right => delta,
            Direction.West or Direction.Left => -delta,
            _ => throw new ArgumentOutOfRangeException()
        };

        [Pure] public T TranslateVerticalDelta<T>(T delta) where T : ISignedNumber<T> => d switch
        {
            Direction.East or Direction.West or Direction.Right or Direction.Left => T.Zero,
            Direction.North or Direction.Forward => delta,
            Direction.South or Direction.Backward => -delta,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}