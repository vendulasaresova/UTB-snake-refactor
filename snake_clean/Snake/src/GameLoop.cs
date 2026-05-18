using System.Diagnostics;

namespace Snake;

/// <summary>
/// Orchestrates the game loop: timing, input polling, ticking logic, rendering.
/// Depends on abstractions (ISnakeRenderer), not concrete implementations.
/// </summary>
public class GameLoop
{
    private const int TickIntervalMs = 500;

    private readonly SnakeGame _game;
    private readonly ISnakeRenderer _renderer;
    private readonly ConsoleInputHandler _input;

    public GameLoop(SnakeGame game, ISnakeRenderer renderer, ConsoleInputHandler input)
    {
        _game     = game;
        _renderer = renderer;
        _input    = input;
    }

    public void Run()
    {
        _renderer.DrawInitialBoard();

        while (_game.IsRunning)
        {
            _renderer.DrawFrame(_game);
            WaitForTickCollectingInput();
            _game.Tick();
        }

        _renderer.DrawGameOver(_game.Score);
    }

    /// <summary>
    /// Waits one tick duration, polling for input the whole time.
    /// Only the last valid direction press within the tick window is applied.
    /// </summary>
    private void WaitForTickCollectingInput()
    {
        var stopwatch = Stopwatch.StartNew();

        while (stopwatch.ElapsedMilliseconds < TickIntervalMs)
        {
            var direction = _input.PollDirection();
            if (direction.HasValue)
                _game.RequestDirectionChange(direction.Value);
        }
    }
}
