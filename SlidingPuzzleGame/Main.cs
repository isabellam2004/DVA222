namespace SlidingPuzzleGame
{
    public class Program
    {
        static void Main()
        {
            Random rnd = new Random();
            int size = rnd.Next(3, 6);

            ClassicPuzzle game = new ClassicPuzzle(size);
            game.Play(SlidingPuzzle<int>.DifficultyLevel.Normal);

            ColorPuzzle cGame = new ColorPuzzle(size);
            cGame.Play(SlidingPuzzle<ConsoleColor>.DifficultyLevel.Normal);
        }
    }
}
