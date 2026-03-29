using System.Collections.Generic;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;

namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public sealed class PatchPuzzleRuntimeRefs
    {
        private readonly IPatchGridView _gridView;
        private readonly IReadOnlyList<IPatchAnchorView> _anchors;

        public IPatchGridView GridView => _gridView;
        public IReadOnlyList<IPatchAnchorView> Anchors => _anchors;

        public PatchPuzzleRuntimeRefs(IPatchGridView gridView, IReadOnlyList<IPatchAnchorView> anchors)
        {
            _gridView = gridView;
            _anchors = anchors;
        }
    }
}