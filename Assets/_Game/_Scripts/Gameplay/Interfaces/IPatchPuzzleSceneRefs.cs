using System.Collections.Generic;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchPuzzleSceneRefs
    {
        IPatchGridView GridView { get; }
        IReadOnlyList<IPatchAnchorView> Anchors { get; }
    }
}