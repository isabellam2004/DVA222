namespace SlidingPuzzleGame
{
    // Directions for sliding the empty space
    enum Direction { Left, Right, Up, Down }

    class Playground<T> : IPlayground<T>      // Represents the game board and handles tile movements
    {
        ITile<T>[,] tiles;               // 2D array representing the board tiles
        int emptyRow;               // current row of the empty tile
        int emptyCol;               // current column of the empty tile
        readonly int size;          // board size (size x size)
        readonly int tileWidth;     // width needed to display the largest number nicely
        readonly string emptyTile;  // string representation of the empty space

        public Playground(ITile<T>[,] initialTiles)
        {
            size = initialTiles.GetLength(0);
            if (size < 2)
                throw new ArgumentException("The board must be at least 2x2!");

            tiles = (ITile<T>[,])initialTiles.Clone();

            tileWidth = (int)Math.Ceiling(Math.Log10(size * size - 1)); // calculate width for display
            emptyTile = new string(' ', TileWidth + 2); // empty tile visual
            
            EmptyCol = EmptyRow = size - 1; // empty tile starts at bottom-right
        }

        public int EmptyRow
        {
            get { return emptyRow; }
            private set { emptyRow = value; }
        }

        public int EmptyCol
        {
            get { return emptyCol; }
            private set { emptyCol = value; }
        }

        public int Size { get { return size; } }
        public int TileWidth { get { return tileWidth; } }
        public string EmptyTile { get { return emptyTile; } }

        public ITile<T> GetTile(int row, int column)
        {
            return tiles[row, column];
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
        private void Swap(int row1, int col1, int row2, int col2)
        {
            var tmp = tiles[row1, col1];
            tiles[row1, col1] = tiles[row2, col2];
            tiles  [row2, col2] = tmp;
        }
    }

    class Shuffler<T> : IShuffler<T>      // Handles shuffling the board by sliding the empty tile in random directions
    {
        public Shuffler() { }

        public void shuffle(IPlayground<T> board, int n)
        {
            Random random = new Random();
            Direction[] directions = (Direction[])Enum.GetValues(typeof(Direction));
            while (n > 0)
                if (board.TryDirection(directions[random.Next(directions.Length)])) --n; // decrement only on successful move
        }
    }

    class ClassicWinCondition : IWinCondition<int>      // Handles checking if the board is in the winning configuration
    {
        public ClassicWinCondition() { }

        public bool Won(IPlayground<int> board)
        {
            // empty tile must be in bottom-right
            if (board.EmptyRow != board.Size - 1 || board.EmptyCol != board.Size - 1)
                return false;
            // all tiles must be in ascending order
            for (int i = 0; i < board.Size; ++i)
                for (int j = 0; j < board.Size; ++j)
                    if (board.GetTile(i, j).Value != i * board.Size + j + 1) return false;
            return true;
        }
    }

    class ColorWinCondition : IWinCondition<ConsoleColor>
    {
        public bool Won(IPlayground<ConsoleColor> board)
        {
            // Check that the empty tile is in the correct position
            if (board.EmptyRow != board.Size - 1 || board.EmptyCol != board.Size - 1)
                return false;

            HashSet<ConsoleColor> visitedColors = new HashSet<ConsoleColor>();
            ConsoleColor previousColor = board.GetTile(0, 0).Value;             // Remember previous color, starting with the first tile

            visitedColors.Add(previousColor);

            for (int i = 0; i < board.Size; ++i)
                for (int j = 0; j < board.Size; ++j)
                {
                    // Ignore the empty tile
                    if (i == board.EmptyRow && j == board.EmptyCol)
                        continue;

                    ConsoleColor currentColor = board.GetTile(i, j).Value;

                    if (currentColor != previousColor)
                    {
                        if (visitedColors.Contains(currentColor))       // If the color has been visited in a previous segment/group, the puzzle is not solved
                            return false;

                        visitedColors.Add(currentColor);
                        previousColor = currentColor;
                    }
                }
            return true;
        }
    }

    class ClassicRenderer : IRenderer<int>
    {
        public ClassicRenderer() { }

        public void Render(IPlayground<int> board)
        {
            for (int i = 0; i < board.Size; ++i)
            {
                Console.Write("|");
                for (int j = 0; j < board.Size; ++j)
                {
                    if (i == board.EmptyRow && j == board.EmptyCol)
                        Console.Write(board.EmptyTile); // show empty space
                    else
                        Console.Write($" {board.GetTile(i, j).DisplayValue.PadLeft(board.TileWidth)} "); // show numbered tile
                    Console.Write("|");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    class ColorRenderer : IRenderer<ConsoleColor>
    {
        public ColorRenderer() { }

        public void Render(IPlayground<ConsoleColor> board)
        {
            for (int i = 0; i < board.Size; ++i)
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.Write("|");
                for (int j = 0; j < board.Size; ++j)
                {
                    if (i == board.EmptyRow && j == board.EmptyCol)
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write(board.EmptyTile); // show empty space
                    }
                    else
                    {
                        ConsoleColor color = board.GetTile(i, j).Value;
                        Console.BackgroundColor = color;
                        Console.Write(board.EmptyTile); // show numbered tile
                    }
                    Console.BackgroundColor = ConsoleColor.Black;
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

        public bool? UserInput(out Direction direction)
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
                    return null;
            }
        }
    }
    class NumberTile : ITile<int>
    {
        public NumberTile(int value)
        {
            Value = value;
            DisplayValue = value.ToString();
        }
        public int Value { get; }
        public string DisplayValue { get; }
    }
    class ColorTile : ITile<ConsoleColor>
    {
        public ColorTile(ConsoleColor color)
        {
            Value = color;
            DisplayValue = color.ToString();
        }
        public ConsoleColor Value { get; }
        public string DisplayValue { get; }
    }
}
