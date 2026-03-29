using System;
using System.Collections.Generic;

namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public sealed class PatchPuzzleModel
    {
        private readonly GridModel _grid;
        private readonly Dictionary<int, PatchModel> _patchesById;

        public GridModel Grid => _grid;

        public PatchPuzzleModel(PatchPuzzleGeneratedLevel level)
        {
            if (level == null)
                throw new ArgumentNullException(nameof(level));

            if (level.Width <= 0)
                throw new ArgumentOutOfRangeException(nameof(level.Width));

            if (level.Height <= 0)
                throw new ArgumentOutOfRangeException(nameof(level.Height));

            _grid = new GridModel(level.Width, level.Height);
            _patchesById = new Dictionary<int, PatchModel>();

            IReadOnlyList<GridPosition> blocked = level.BlockedCells;
            for (int i = 0; i < blocked.Count; i++)
            {
                GridPosition cell = blocked[i];
                _grid.SetBlocked(cell.X, cell.Y, true);
            }

            IReadOnlyList<PatchPuzzleGeneratedLevel.PatchData> patches = level.Patches;

            for (int i = 0; i < patches.Count; i++)
            {
                PatchPuzzleGeneratedLevel.PatchData entry = patches[i];

                int id = entry.PatchId;
                if (id <= 0)
                    throw new ArgumentOutOfRangeException(nameof(entry.PatchId));

                if (_patchesById.ContainsKey(id))
                    throw new ArgumentException("Duplicate patch id in generated level: " + id);

                int area = entry.Area;
                if (area <= 0)
                    throw new ArgumentOutOfRangeException(nameof(entry.Area));

                GridPosition anchor = entry.AnchorCell;

                if (!_grid.IsInside(anchor.X, anchor.Y))
                    throw new ArgumentOutOfRangeException(nameof(entry.AnchorCell), "Patch anchor is outside the grid.");

                if (_grid.IsBlocked(anchor.X, anchor.Y))
                    throw new ArgumentOutOfRangeException(nameof(entry.AnchorCell), "Patch anchor is blocked.");

                PatchModel patch = new PatchModel(id, area, anchor);
                _patchesById.Add(patch.PatchId, patch);
            }
        }

        public PatchModel GetPatch(int patchId)
        {
            if (!_patchesById.TryGetValue(patchId, out PatchModel patch))
                throw new KeyNotFoundException("Patch not found: " + patchId);

            return patch;
        }

        public IReadOnlyCollection<PatchModel> GetAllPatches()
        {
            return _patchesById.Values;
        }
    }
}
