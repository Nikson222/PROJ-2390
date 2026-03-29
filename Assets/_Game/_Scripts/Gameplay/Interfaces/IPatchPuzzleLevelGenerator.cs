using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Services
{
    public interface IPatchPuzzleLevelGenerator
    {
        PatchPuzzleGeneratedLevel Generate(int size, int? seed = null);
    }
}