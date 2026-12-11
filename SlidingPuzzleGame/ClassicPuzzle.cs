namespace SlidingPuzzleGame
{
	public class ClassicPuzzle
	{
		SlidingPuzzle<int> game;
        readonly string Goal = "Slide the numbered tiles until they appear in ascending order with the empty space in the final position.";

        public ClassicPuzzle(int size)
		{
            ITile<int>[,] tiles = new ITile<int>[size, size];

            // Initialize tiles in the winning configuration
            for (int i = 0; i < size; ++i)
                for (int j = 0; j < size; ++j)
                    tiles[i, j] = new NumberTile(i * size + j + 1);

            game = new SlidingPuzzle<int>(
                new Playground<int>(tiles), 
                new Shuffler<int>(), 
                new ClassicWinCondition(), 
                new ClassicRenderer(), 
                new InputHandling(), 
                Goal);

        }

        public void Play()

        {
            game.Play(SlidingPuzzle<int>.DifficultyLevel.Normal);
        }

        
	}
}