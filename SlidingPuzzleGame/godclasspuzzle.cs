namespace SlidingPuzzleGame
{
    // The god-class implementation of the Sliding Puzzle game
    class SlidingPuzzle
    {
        const string Goal = "Slide the numbered tiles until they appear in ascending order with the empty space in the final position.";
        IPlayground board;
        IShuffler shuffler;
        IWinCondition winCondition;
        IRenderer renderer;
        IInputHandling inputHandler;

        public SlidingPuzzle(IPlayground board, IShuffler shuffler, IWinCondition winCondition, IRenderer renderer, IInputHandling inputHandler)
        {
            this.board = board;
            this.shuffler = shuffler;
            this.winCondition = winCondition;
            this.renderer = renderer;
            this.inputHandler = inputHandler;
        }

        // Difficulty levels affect the number of shuffle moves
        public enum DifficultyLevel { Dumb = 1, Normal = 10, Hard = 100 };

        // Game state tracking
        enum GameState { Playing, Win, Exit };


        // Slide the empty space in the specified direction. Returns true if the move was successful
        bool Slide(Direction direction) => board.TryDirection(direction);

        // Shuffle the board by sliding the empty tile n times in random directions
        void Shuffle(int n) => shuffler.shuffel(board, n);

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

    // Program entry point
    class Program
    {
        public static void Main(string[] args)
        {
            Random rnd = new Random();

            Playground playground = new Playground(rnd.Next(3, 6));
            Shuffler shuffler = new Shuffler();
            WinCondition winCondition = new WinCondition();
            Renderer renderer = new Renderer();
            InputHandling inputHandler = new InputHandling();
            
            // create a random 3x3 to 5x5 sliding puzzle
            var g = new SlidingPuzzle(playground, shuffler, winCondition, renderer, inputHandler);
            g.Play(SlidingPuzzle.DifficultyLevel.Normal);
        }
    }
}