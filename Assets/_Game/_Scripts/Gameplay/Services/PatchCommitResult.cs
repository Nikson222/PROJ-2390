using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Services
{
    public readonly struct PatchCommitResult
    {
        public readonly bool Success;
        public readonly bool HadPrevious;
        public readonly GridRect PreviousRect;
        public readonly GridRect NewRect;

        public PatchCommitResult(bool success, bool hadPrevious, GridRect previousRect, GridRect newRect)
        {
            Success = success;
            HadPrevious = hadPrevious;
            PreviousRect = previousRect;
            NewRect = newRect;
        }
    }
}