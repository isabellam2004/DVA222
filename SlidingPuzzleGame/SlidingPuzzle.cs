namespace SlidingPuzzleGame
{
    // The god-class implementation of the Sliding Puzzle game
    class SlidingPuzzle<T>
    {
        IPlayground<T> board;
        IShuffler<T> shuffler;
        IWinCondition<T> winCondition;
        IRenderer<T> renderer;
        IInputHandling inputHandler;
        readonly string Goal;

        public SlidingPuzzle(IPlayground<T> board, IShuffler<T> shuffler, IWinCondition<T> winCondition, IRenderer<T> renderer, IInputHandling inputHandler, string goal)
        {
            this.board = board;
            this.shuffler = shuffler;
            this.winCondition = winCondition;
            this.renderer = renderer;
            this.inputHandler = inputHandler;
            Goal = goal;
        }

        // Difficulty levels affect the number of shuffle moves
        public enum DifficultyLevel { Dumb = 1, Normal = 10, Hard = 100 };

        // Game state tracking
        enum GameState { Playing, Win, Exit };


        // Slide the empty space in the specified direction. Returns true if the move was successful
        bool Slide(Direction direction) => board.TryDirection(direction);

        // Shuffle the board by sliding the empty tile n times in random directions
        void Shuffle(int n) => shuffler.shuffle(board, n);

        // Check if the board is in the winning configuration
        bool Win() => winCondition.Won(board);

        // Display the board to the console
        public void DisplayBoard() => renderer.Render(board);

        // Main game loop
        public void Play(DifficultyLevel level)
        {
            Shuffle((int)level); // shuffle the board based on difficulty
            GameState state = GameState.Playing;
            Console.Clear();
            Console.WriteLine(Goal + "\n");
            DisplayBoard();
            Console.Write("Move the empty cell with the arrow-keys ");

            Direction direction;

            while (state == GameState.Playing)
            {
                if (Console.KeyAvailable)
                {
                    bool? input = inputHandler.UserInput(out direction);

                    if (input != null)  // If the value isn't null (the user input is left, right, up, down or escape)
                    {
                        if ((bool)input) // If the value is true (the user input is not escape)
                            Slide(direction);
                        else
                            state = GameState.Exit;
                    }

                    Console.Clear();
                    Console.WriteLine(Goal + "\n");
                    DisplayBoard();
                    if (Win()) // check win condition after every move
                        state = GameState.Win;
                    if (state == GameState.Playing)
                        Console.Write("Move the empty cell with the arrow-keys ");
                }
            }

            // Game over messages
            if (state == GameState.Win)
                Console.WriteLine("Congrats!");
            else
                Console.WriteLine("GAME OVER!");
        }
    }
}