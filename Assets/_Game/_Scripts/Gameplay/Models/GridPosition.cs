namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public readonly struct GridPosition
    {
        public readonly int X;
        public readonly int Y;

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}