namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public readonly struct GridRect
    {
        public readonly int XMin;
        public readonly int YMin;
        public readonly int Width;
        public readonly int Height;

        public int XMax => XMin + Width - 1;
        public int YMax => YMin + Height - 1;

        public GridRect(int xMin, int yMin, int width, int height)
        {
            XMin = xMin;
            YMin = yMin;
            Width = width;
            Height = height;
        }

        public bool IsValid => Width > 0 && Height > 0;
    }
}