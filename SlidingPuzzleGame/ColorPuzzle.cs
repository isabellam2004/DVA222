namespace SlidingPuzzleGame
{
	// Color game

	class ColorPuzzle
	{
        readonly string Goal = "Slide the colored tiles until they appear in the correct order with the empty space in the final position.";
        readonly SlidingPuzzle<ConsoleColor> game;

        ConsoleColor[] colors =         // Array of colors for the tiles
        {
            ConsoleColor.Red,
            ConsoleColor.Green,
            ConsoleColor.Blue,
            ConsoleColor.Yellow,
            ConsoleColor.Magenta
        };

        public ColorPuzzle(int size)
		{
            ITile<ConsoleColor>[,] tiles = new ITile<ConsoleColor>[size, size];

            // Initialize tiles in the winning configuration
            for (int i = 0; i < size; ++i)
                for (int j = 0; j < size; ++j)
                    tiles[i, j] = new ColorTile(colors[i * colors.Length / size]);

            game = new SlidingPuzzle<ConsoleColor>(
                new Playground<ConsoleColor>(tiles),
                new Shuffler<ConsoleColor>(),
                new ColorWinCondition(),
                new ColorRenderer(),
                new InputHandling(),
                Goal);
        }

        public void Play(SlidingPuzzle<ConsoleColor>.DifficultyLevel difficulty)
        {
            game.Play(difficulty);
        }
    }
}