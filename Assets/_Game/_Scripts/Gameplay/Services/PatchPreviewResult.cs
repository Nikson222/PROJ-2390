using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Services
{
    public readonly struct PatchPreviewResult
    {
        public readonly bool HasRect;
        public readonly GridRect Rect;
        public readonly bool IsValid;

        public PatchPreviewResult(bool hasRect, GridRect rect, bool isValid)
        {
            HasRect = hasRect;
            Rect = rect;
            IsValid = isValid;
        }
    }
}