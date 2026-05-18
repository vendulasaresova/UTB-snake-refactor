using Snake;

const int BoardWidth  = 32;
const int BoardHeight = 16;

var game     = new SnakeGame(BoardWidth, BoardHeight);
var renderer = new ConsoleRenderer(BoardWidth, BoardHeight);
var input    = new ConsoleInputHandler();
var loop     = new GameLoop(game, renderer, input);

loop.Run();
