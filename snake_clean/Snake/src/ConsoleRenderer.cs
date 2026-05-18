using static System.Console;

namespace Snake;

/// <summary>
/// Renders the game to the system console.
/// All Console.* calls are contained in this class — nowhere else.
/// </summary>
public class ConsoleRenderer : ISnakeRenderer
{
    private const char WallChar      = '■';
    private const char SnakeHeadChar = '■';
    private const char SnakeBodyChar = '■';
    private const char FoodChar      = '■';
    private const char EmptyChar     = ' ';

    private readonly int _boardWidth;
    private readonly int _boardHeight;
    private readonly string _emptyRow;

    public ConsoleRenderer(int boardWidth, int boardHeight)
    {
        _boardWidth  = boardWidth;
        _boardHeight = boardHeight;
        _emptyRow    = new string(EmptyChar, boardWidth - 2);

        WindowWidth  = boardWidth;
        WindowHeight = boardHeight;
        CursorVisible = false;
    }

    public void DrawInitialBoard()
    {
        Clear();
        DrawBorder();
    }

    public void DrawFrame(SnakeGame game)
    {
        ClearInnerBoard();
        DrawFood(game.FoodPosition);
        DrawSnakeBody(game.Body);
        DrawSnakeHead(game.HeadPosition);
    }

    public void DrawGameOver(int score)
    {
        SetCursorPosition(_boardWidth / 5, _boardHeight / 2);
        ForegroundColor = ConsoleColor.White;
        Write($"Game over!  Score: {score - 5}");
        SetCursorPosition(_boardWidth / 5, _boardHeight / 2 + 1);
        Write("Press any key to exit...");
        ReadKey(true);
    }

    private void DrawBorder()
    {
        ForegroundColor = ConsoleColor.White;
        var horizontalBar = new string(WallChar, _boardWidth);

        SetCursorPosition(0, 0);
        Write(horizontalBar);

        SetCursorPosition(0, _boardHeight - 1);
        Write(horizontalBar);

        for (int row = 1; row < _boardHeight - 1; row++)
        {
            SetCursorPosition(0, row);
            Write(WallChar);
            SetCursorPosition(_boardWidth - 1, row);
            Write(WallChar);
        }
    }

    /// <summary>
    /// Overwrites only the inner cells with spaces — avoids full Console.Clear()
    /// which causes flickering.
    /// </summary>
    private void ClearInnerBoard()
    {
        ForegroundColor = ConsoleColor.Black;
        for (int row = 1; row < _boardHeight - 1; row++)
        {
            SetCursorPosition(1, row);
            Write(_emptyRow);
        }
    }

    private void DrawSnakeHead(Position pos)
    {
        ForegroundColor = ConsoleColor.Red;
        SetCursorPosition(pos.X, pos.Y);
        Write(SnakeHeadChar);
    }

    private void DrawSnakeBody(IReadOnlyCollection<Position> body)
    {
        ForegroundColor = ConsoleColor.Green;
        foreach (var segment in body)
        {
            SetCursorPosition(segment.X, segment.Y);
            Write(SnakeBodyChar);
        }
    }

    private void DrawFood(Position pos)
    {
        ForegroundColor = ConsoleColor.Cyan;
        SetCursorPosition(pos.X, pos.Y);
        Write(FoodChar);
    }
}
