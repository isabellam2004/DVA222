namespace SlidingPuzzleGame
{
    public class Program
    {
        static void Main()
        {
            ClassicPuzzle game = new ClassicPuzzle(3);
            game.Play();

            ColorPuzzle cGame = new ColorPuzzle(3);
            cGame.Play();
        }
    }
}
