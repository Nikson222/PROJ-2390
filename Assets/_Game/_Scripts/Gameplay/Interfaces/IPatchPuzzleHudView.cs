using System;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchPuzzleHudView
    {
        event Action ShuffleClicked;
        void SetShuffleInteractable(bool interactable);
    }
}