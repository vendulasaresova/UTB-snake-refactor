namespace Snake;

/// <summary>
/// Defines the rendering contract.
/// Any UI (console, GUI, tests) implements this interface.
/// The game logic never depends on a concrete renderer.
/// </summary>
public interface ISnakeRenderer
{
    void DrawInitialBoard();
    void DrawFrame(SnakeGame game);
    void DrawGameOver(int score);
}
