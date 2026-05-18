namespace Snake;

/// <summary>
/// Contains all game logic for Snake.
/// Has no knowledge of how the game is rendered or how input arrives.
/// </summary>
public class SnakeGame
{
    private const int InitialSnakeLength = 5;

    private readonly int _boardWidth;
    private readonly int _boardHeight;
    private readonly Random _random;

    private readonly Queue<Position> _body;
    private Direction _currentDirection;

    public Position HeadPosition { get; private set; }
    public Position FoodPosition { get; private set; }
    public int Score { get; private set; }
    public GameState State { get; private set; }

    public IReadOnlyCollection<Position> Body => _body;
    public bool IsRunning => State == GameState.Running;

    public SnakeGame(int boardWidth, int boardHeight)
    {
        _boardWidth  = boardWidth;
        _boardHeight = boardHeight;
        _random      = new Random();
        _body        = new Queue<Position>();

        HeadPosition      = new Position(boardWidth / 2, boardHeight / 2);
        _currentDirection = Direction.Right;
        Score             = InitialSnakeLength;
        State             = GameState.Running;

        FoodPosition = SpawnFood();
    }

    /// <summary>
    /// Requests a direction change. Ignored if the new direction is opposite
    /// to the current one (snake cannot reverse).
    /// </summary>
    public void RequestDirectionChange(Direction newDirection)
    {
        if (!_currentDirection.IsOpposite(newDirection))
            _currentDirection = newDirection;
    }

    /// <summary>
    /// Advances the game by one tick. Should be called once per frame.
    /// </summary>
    public void Tick()
    {
        if (!IsRunning) return;

        var nextHead = HeadPosition.Move(_currentDirection);

        if (IsOutOfBounds(nextHead) || IsBodyCollision(nextHead))
        {
            State = GameState.GameOver;
            return;
        }

        _body.Enqueue(HeadPosition);
        HeadPosition = nextHead;

        if (HeadPosition == FoodPosition)
        {
            Score++;
            FoodPosition = SpawnFood();
        }

        TrimBodyToLength(Score);
    }

    private void TrimBodyToLength(int maxLength)
    {
        while (_body.Count >= maxLength)
            _body.Dequeue();
    }

    private Position SpawnFood()
    {
        Position candidate;
        do
        {
            candidate = new Position(
                _random.Next(1, _boardWidth  - 1),
                _random.Next(1, _boardHeight - 1)
            );
        }
        while (IsBodyCollision(candidate) || candidate == HeadPosition);

        return candidate;
    }

    private bool IsOutOfBounds(Position pos) =>
        pos.X <= 0 || pos.X >= _boardWidth  - 1 ||
        pos.Y <= 0 || pos.Y >= _boardHeight - 1;

    private bool IsBodyCollision(Position pos) =>
        _body.Contains(pos);
}
