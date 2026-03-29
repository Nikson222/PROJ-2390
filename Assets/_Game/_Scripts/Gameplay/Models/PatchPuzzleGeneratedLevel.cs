using System;
using System.Collections.Generic;

namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public sealed class PatchPuzzleGeneratedLevel
    {
        private readonly int _width;
        private readonly int _height;
        private readonly IReadOnlyList<GridPosition> _blockedCells;
        private readonly IReadOnlyList<PatchData> _patches;

        public int Width => _width;
        public int Height => _height;
        public IReadOnlyList<GridPosition> BlockedCells => _blockedCells;
        public IReadOnlyList<PatchData> Patches => _patches;

        public PatchPuzzleGeneratedLevel(
            int width,
            int height,
            IReadOnlyList<GridPosition> blockedCells,
            IReadOnlyList<PatchData> patches)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));

            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            if (blockedCells == null)
                throw new ArgumentNullException(nameof(blockedCells));

            if (patches == null)
                throw new ArgumentNullException(nameof(patches));

            _width = width;
            _height = height;
            _blockedCells = blockedCells;
            _patches = patches;
        }

        public readonly struct PatchData
        {
            public readonly int PatchId;
            public readonly int Area;
            public readonly GridPosition AnchorCell;

            public PatchData(int patchId, int area, GridPosition anchorCell)
            {
                PatchId = patchId;
                Area = area;
                AnchorCell = anchorCell;
            }
        }
    }
}