using System;
using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Gameplay.PatchPuzzle.Configs
{
    [CreateAssetMenu(fileName = "PatchPuzzleLevelConfig", menuName = "Configs/PatchPuzzle/LevelConfig", order = 1)]
    public sealed class PatchPuzzleLevelConfig : ScriptableObject
    {
        [SerializeField] private int _width = 8;
        [SerializeField] private int _height = 8;

        [SerializeField] private List<GridCell> _blockedCells = new List<GridCell>();
        [SerializeField] private List<PatchEntry> _patches = new List<PatchEntry>();

        public int Width => _width;
        public int Height => _height;

        public IReadOnlyList<GridCell> BlockedCells => _blockedCells;
        public IReadOnlyList<PatchEntry> Patches => _patches;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_width < 1)
                _width = 1;

            if (_height < 1)
                _height = 1;

            AutoAssignPatchIds();
        }

        private void AutoAssignPatchIds()
        {
            if (_patches == null)
                return;

            HashSet<int> used = new HashSet<int>();

            for (int i = 0; i < _patches.Count; i++)
            {
                PatchEntry entry = _patches[i];
                if (entry == null)
                    continue;

                if (entry._patchId > 0 && !used.Contains(entry._patchId))
                    used.Add(entry._patchId);
            }

            int nextId = 1;

            for (int i = 0; i < _patches.Count; i++)
            {
                PatchEntry entry = _patches[i];
                if (entry == null)
                    continue;

                if (entry._patchId > 0 && !used.Contains(entry._patchId))
                    used.Add(entry._patchId);

                if (entry._patchId > 0 && CountOccurrences(entry._patchId) == 1)
                    continue;

                while (used.Contains(nextId))
                    nextId++;

                entry._patchId = nextId;
                used.Add(nextId);
            }
        }

        private int CountOccurrences(int id)
        {
            int count = 0;

            for (int i = 0; i < _patches.Count; i++)
            {
                PatchEntry entry = _patches[i];
                if (entry == null)
                    continue;

                if (entry._patchId == id)
                    count++;
            }

            return count;
        }
#endif

        [Serializable]
        public sealed class PatchEntry
        {
            [SerializeField] internal int _patchId = 0;
            [SerializeField] private int _area = 4;
            [SerializeField] private GridCell _anchorCell;

            public int PatchId => _patchId;
            public int Area => _area;
            public GridCell AnchorCell => _anchorCell;
        }

        [Serializable]
        public struct GridCell
        {
            [SerializeField] private int _x;
            [SerializeField] private int _y;

            public int X => _x;
            public int Y => _y;

            public GridCell(int x, int y)
            {
                _x = x;
                _y = y;
            }
        }
    }
}
