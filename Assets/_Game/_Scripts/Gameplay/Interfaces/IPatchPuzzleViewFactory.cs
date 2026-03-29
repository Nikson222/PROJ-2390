using System.Collections.Generic;
using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchPuzzleViewFactory
    {
        PatchPuzzleRuntimeRefs Create(IReadOnlyCollection<PatchModel> patches);
        void Destroy();
    }
}