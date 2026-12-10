namespace SlidingPuzzleGame
{
    // Directions for sliding the empty space
    enum Direction { Left, Right, Up, Down }

    class Playground : IPlayground
    {
        int[,] tiles;               // 2D array representing the board tiles
        int emptyRow;               // current row of the empty tile
        int emptyCol;               // current column of the empty tile
        readonly int size;          // board size (size x size)
        readonly int tileWidth;     // width needed to display the largest number nicely
        readonly string emptyTile;  // string representation of the empty space

        public Playground(int size)
        {
            if (size < 2)
                throw new ArgumentException("The board must be at least 2x2!");

            this.size = size;
            tiles = new int[size, size];
            tileWidth = (int)Math.Ceiling(Math.Log10(size * size - 1)); // calculate width for display
            emptyTile = new string(' ', TileWidth + 2); // empty tile visual
            EmptyCol = EmptyRow = size - 1; // empty tile starts at bottom-right
            
            // initialize tiles in the winning configuration (ascending order)
            for (int i = 0; i < size; ++i)
                for (int j = 0; j < size; ++j)
                    tiles[i, j] = i * size + j + 1;
        }

        public int[,] Tiles
        {
            get { return tiles; }
            set { tiles = value; }
        }

        public int EmptyRow
        {
            get { return emptyRow; }
            set { emptyRow = value; }
        }

        public int EmptyCol
        {
            get { return emptyCol; }
            set { emptyCol = value; }
        }

        public int Size { get { return size; } }
        public int TileWidth { get { return tileWidth; } }
        public string EmptyTile { get { return emptyTile; } }

        public int GetTile(int row, int column)
        {
            return Tiles[row, column];
        }

        // Slide the empty space in the specified direction. Returns true if the move was successful
        public bool TryDirection(Direction direction)
        {
            switch (direction)
            {
                case Direction.Left:
                    if (EmptyCol == 0) return false; // cannot move left
                    Swap(EmptyRow, EmptyCol, EmptyRow, --EmptyCol); // swap with left tile
                    return true;
                case Direction.Right:
                    if (EmptyCol == Size - 1) return false; // cannot move right
                    Swap(EmptyRow, EmptyCol, EmptyRow, ++EmptyCol); // swap with right tile
                    return true;
                case Direction.Up:
                    if (EmptyRow == 0) return false; // cannot move up
                    Swap(EmptyRow, EmptyCol, --EmptyRow, EmptyCol); // swap with above tile
                    return true;
                case Direction.Down:
                    if (EmptyRow == Size - 1) return false; // cannot move down
                    Swap(EmptyRow, EmptyCol, ++EmptyRow, EmptyCol); // swap with below tile
                    return true;
                default:
                    throw new ArgumentException("Unexpected direction");
            }
        }

        // Swap the values of two tiles on the board
        public void Swap(int row1, int col1, int row2, int col2)
        {
            var tmp = Tiles[row1, col1];
            Tiles[row1, col1] = Tiles[row2, col2];
            Tiles[row2, col2] = tmp;
        }
    }

    class Shuffler : IShuffler
    {
        public Shuffler() { }

        public void shuffel(IPlayground board, int n)
        {
            Random random = new Random();
            Direction[] directions = (Direction[])Enum.GetValues(typeof(Direction));
            while (n > 0)
                if (board.TryDirection(directions[random.Next(directions.Length)])) --n; // decrement only on successful move
        }
    }

    class WinCondition : IWinCondition
    {
        public WinCondition() { }

        public bool Won(IPlayground board)
        {
            // empty tile must be in bottom-right
            if (board.EmptyRow != board.Size - 1 || board.EmptyCol != board.Size - 1)
                return false;
            // all tiles must be in ascending order
            for (int i = 0; i < board.Size; ++i)
                for (int j = 0; j < board.Size; ++j)
                    if (board.Tiles[i, j] != i * board.Size + j + 1) return false;
            return true;
        }
    }

    class Renderer : IRenderer
    {
        public Renderer() { }

        public void Render(IPlayground board)
        {
            for (int i = 0; i < board.Size; ++i)
            {
                Console.Write("|");
                for (int j = 0; j < board.Size; ++j)
                {
                    if (i == board.EmptyRow && j == board.EmptyCol)
                        Console.Write(board.EmptyTile); // show empty space
                    else
                        Console.Write($" {board.Tiles[i, j].ToString().PadLeft(board.TileWidth)} "); // show numbered tile
                    Console.Write("|");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    class InputHandling : IInputHandling
    {
        public InputHandling() { }

        public bool UserInput(out Direction direction)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);  // read key without showing it
            switch (key.Key)
            {
                case ConsoleKey.LeftArrow:
                    direction = Direction.Left;
                    return true;
                case ConsoleKey.RightArrow:
                    direction = Direction.Right;
                    return true;
                case ConsoleKey.UpArrow:
                    direction = Direction.Up;
                    return true;
                case ConsoleKey.DownArrow:
                    direction = Direction.Down;
                    return true;
                case ConsoleKey.Escape: // exit the game
                    direction = Direction.Left;
                    return false;
                default:
                    direction = Direction.Left;
                    return false;
            }
        }
    }
}
