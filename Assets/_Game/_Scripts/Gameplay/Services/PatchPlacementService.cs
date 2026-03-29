using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Services
{
    public sealed class PatchPlacementService
    {
        private readonly IPatchPuzzleModelProvider _modelProvider;

        public PatchPlacementService(IPatchPuzzleModelProvider modelProvider)
        {
            _modelProvider = modelProvider;
        }

        public PatchPreviewResult Preview(int patchId, GridPosition pointerCell)
        {
            PatchPuzzleModel model = _modelProvider.Model;

            PatchModel patch = model.GetPatch(patchId);
            GridPosition anchor = patch.AnchorCell;

            int dx = pointerCell.X - anchor.X;
            int dy = pointerCell.Y - anchor.Y;

            int signX = dx >= 0 ? 1 : -1;
            int signY = dy >= 0 ? 1 : -1;

            int width = Abs(dx) + 1;
            int height = Abs(dy) + 1;

            GridRect rect = BuildRect(anchor, width, height, signX, signY);

            int selectedArea = width * height;
            bool withinPatchArea = selectedArea > 0 && selectedArea <= patch.Area;

            bool canPlace = withinPatchArea && model.Grid.CanPlace(rect, patchId);

            return new PatchPreviewResult(true, rect, canPlace);
        }

        public PatchCommitResult Commit(int patchId, GridRect rect)
        {
            PatchPuzzleModel model = _modelProvider.Model;

            PatchModel patch = model.GetPatch(patchId);

            if (!rect.IsValid)
                return new PatchCommitResult(false, patch.HasPlacement, patch.Placement, patch.Placement);

            int selectedArea = rect.Width * rect.Height;
            if (selectedArea <= 0 || selectedArea > patch.Area)
                return new PatchCommitResult(false, patch.HasPlacement, patch.Placement, patch.Placement);

            GridModel grid = model.Grid;

            bool canPlace = grid.CanPlace(rect, patchId);
            if (!canPlace)
                return new PatchCommitResult(false, patch.HasPlacement, patch.Placement, patch.Placement);

            bool hadPrevious = patch.HasPlacement;
            GridRect previous = patch.Placement;

            grid.Place(rect, patchId);
            patch.SetPlacement(rect);

            return new PatchCommitResult(true, hadPrevious, previous, rect);
        }

        public bool IsSolved()
        {
            return _modelProvider.Model.Grid.IsFullyCovered();
        }

        private static GridRect BuildRect(GridPosition anchor, int width, int height, int signX, int signY)
        {
            if (width <= 0)
                width = 1;

            if (height <= 0)
                height = 1;

            int xMin = signX >= 0 ? anchor.X : anchor.X - (width - 1);
            int yMin = signY >= 0 ? anchor.Y : anchor.Y - (height - 1);

            return new GridRect(xMin, yMin, width, height);
        }

        private static int Abs(int value)
        {
            return value < 0 ? -value : value;
        }
    }
}
