using System;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchPuzzleModeSelectView
    {
        event Action Size4Clicked;
        event Action Size8Clicked;
        event Action Size12Clicked;

        void SetSelectedSize(int size, bool animate);
    }
}