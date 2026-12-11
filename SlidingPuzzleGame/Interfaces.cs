namespace SlidingPuzzleGame
{
    interface IPlayground<T>
    {
        int EmptyRow {  get; }
        int EmptyCol {  get; }
        int Size {  get; }
        int TileWidth {  get; }
        string EmptyTile {  get; }
        // Return a tile in the playgorund
        ITile<T> GetTile(int row, int column);
        // Try a direction
        bool TryDirection(Direction direction);
    }

    interface IShuffler<T>
    {
        void shuffle(IPlayground<T> playground, int moves);
    }

    interface IWinCondition<T>
    {
        bool Won(IPlayground<T> playground);
    }

    interface IRenderer<T>
    {
        void Render(IPlayground<T> playground);
    }

    interface IInputHandling
    {
        bool? UserInput(out Direction direction);
    }

    interface ITile<T>
    {
        T Value { get; }
        string DisplayValue { get; }
    }
}
