using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Services
{
    public interface IPatchPuzzleModelProvider
    {
        PatchPuzzleModel Model { get; }
        void SetModel(PatchPuzzleModel model);
    }
}