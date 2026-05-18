using static System.Console;

namespace Snake;

/// <summary>
/// Reads console input and translates it into Direction values.
/// No game logic here — only key-to-direction mapping.
/// </summary>
public class ConsoleInputHandler
{
    private static readonly Dictionary<ConsoleKey, Direction> KeyDirectionMap = new()
    {
        [ConsoleKey.UpArrow]    = Direction.Up,
        [ConsoleKey.DownArrow]  = Direction.Down,
        [ConsoleKey.LeftArrow]  = Direction.Left,
        [ConsoleKey.RightArrow] = Direction.Right,
    };

    /// <summary>
    /// Reads all buffered key presses and returns the last valid direction
    /// pressed during the polling window, or null if none.
    /// </summary>
    public Direction? PollDirection()
    {
        Direction? lastDirection = null;

        while (KeyAvailable)
        {
            var key = ReadKey(intercept: true).Key;
            if (KeyDirectionMap.TryGetValue(key, out var direction))
                lastDirection = direction;
        }

        return lastDirection;
    }
}
