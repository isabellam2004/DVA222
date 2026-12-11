namespace SlidingPuzzleGame
{
	// Color game

	public class ColorPuzzle
	{
        readonly string Goal = "Group tiles by color.";
        readonly SlidingPuzzle<ConsoleColor> game;

        ConsoleColor[] colors =
        {
            ConsoleColor.Red,
            ConsoleColor.Green,
            ConsoleColor.Blue,
            ConsoleColor.Yellow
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

        public void Play()
        {
            game.Play(SlidingPuzzle<ConsoleColor>.DifficultyLevel.Normal);
        }

    }
}