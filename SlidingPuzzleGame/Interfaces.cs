namespace SlidingPuzzleGame
{
    interface IPlayground
    {
        int[,] Tiles { get; }
        int EmptyRow {  get; }
        int EmptyCol {  get; }
        int Size {  get; }
        int TileWidth {  get; }
        string EmptyTile {  get; }
        // Return a tile in the playgorund
        int GetTile(int row, int column);
        // Try a direction
        bool TryDirection(Direction direction);
    }

    interface IShuffler
    {
        void shuffel(IPlayground playground, int moves);
    }

    interface IWinCondition
    {
        bool Won(IPlayground playground);
    }

    interface IRenderer
    {
        void Render(IPlayground playground);
    }

    interface IInputHandling
    {
        bool? UserInput(out Direction direction);
    }
}
