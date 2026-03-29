using UnityEngine;

namespace CodeBase.Gameplay.PatchPuzzle.Configs
{
    [CreateAssetMenu(fileName = "PatchPuzzleGenerationConfig", menuName = "Configs/PatchPuzzle/GenerationConfig", order = 2)]
    public sealed class PatchPuzzleGenerationConfig : ScriptableObject
    {
        [Header("Splitting (partition into rectangles)")]
        [SerializeField] private int _splitIterations4 = 8;
        [SerializeField] private int _splitIterations8 = 24;
        [SerializeField] private int _splitIterations12 = 48;

        [Header("Blocked rectangles chance")]
        [Range(0f, 0.6f)]
        [SerializeField] private float _blockedRectChance4 = 0.10f;

        [Range(0f, 0.6f)]
        [SerializeField] private float _blockedRectChance8 = 0.18f;

        [Range(0f, 0.6f)]
        [SerializeField] private float _blockedRectChance12 = 0.22f;

        [Header("Safety")]
        [SerializeField] private int _minPatchCount = 3;

        public int GetSplitIterations(int size)
        {
            if (size <= 4)
                return _splitIterations4;

            if (size <= 8)
                return _splitIterations8;

            return _splitIterations12;
        }

        public float GetBlockedRectChance(int size)
        {
            if (size <= 4)
                return _blockedRectChance4;

            if (size <= 8)
                return _blockedRectChance8;

            return _blockedRectChance12;
        }

        public int MinPatchCount => _minPatchCount;
    }
}