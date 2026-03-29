using System;
using System.Numerics;
using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchGridView
    {
        void Initialize(int width, int height, bool[,] blocked);
        bool TryScreenToCell(Vector2 screenPosition, out GridPosition cell);

        void ShowPreview(GridRect rect, bool isValid, GridPosition anchorCell);
        void HidePreview();

        void ClearPlacement(GridRect rect);
        void ApplyPlacement(GridRect rect, GridPosition anchorCell);

        void AnimatePreviewCollapse(Vector2 screenTarget, Action onComplete);
        void AnimatePreviewCollapseToWorld(Vector3 worldTarget, Action onComplete);
        void AnimateCellsCollapse(GridRect rect, GridPosition anchorCell, Vector3 worldTarget, Action onComplete);

        CellRectInfo GetCellRectInfo(GridPosition cell);
        Vector4 GetFilledColor();

        void SetAlpha(float alpha);
        void AnimateFade(float targetAlpha, float duration, Action onComplete);
    }
}