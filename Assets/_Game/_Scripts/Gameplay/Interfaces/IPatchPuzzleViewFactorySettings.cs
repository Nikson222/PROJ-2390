using CodeBase.Gameplay.PatchPuzzle.Views;
using UnityEngine;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchPuzzleViewFactorySettings
    {
        RectTransform GridParent { get; }
        RectTransform AnchorsParent { get; }

        PatchGridView GridPrefab { get; }
        PatchAnchorView AnchorPrefab { get; }
    }
}