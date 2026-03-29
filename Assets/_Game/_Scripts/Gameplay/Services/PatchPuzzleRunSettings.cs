using System;

namespace _Game._Scripts._Infrastructure.Services
{
    public sealed class PatchPuzzleRunSettings : IPatchPuzzleRunSettings
    {
        private int _gridSize = 8;

        public int GridSize => _gridSize;

        public void SetGridSize(int size)
        {
            if (size != 6 && size != 8 && size != 10)
                throw new ArgumentOutOfRangeException(nameof(size), "Allowed sizes: 4, 8, 12.");

            _gridSize = size;
        }
    }
}