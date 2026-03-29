using System;

namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public sealed class PatchModel
    {
        private readonly int _patchId;
        private readonly int _area;
        private readonly GridPosition _anchorCell;

        private bool _hasPlacement;
        private GridRect _placement;

        public int PatchId => _patchId;
        public int Area => _area;
        public GridPosition AnchorCell => _anchorCell;

        public bool HasPlacement => _hasPlacement;
        public GridRect Placement => _placement;

        public PatchModel(int patchId, int area, GridPosition anchorCell)
        {
            if (patchId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patchId));

            if (area <= 0)
                throw new ArgumentOutOfRangeException(nameof(area));

            _patchId = patchId;
            _area = area;
            _anchorCell = anchorCell;

            _hasPlacement = false;
            _placement = new GridRect(0, 0, 0, 0);
        }

        public void SetPlacement(GridRect rect)
        {
            _hasPlacement = rect.IsValid;
            _placement = rect;
        }
    }
}