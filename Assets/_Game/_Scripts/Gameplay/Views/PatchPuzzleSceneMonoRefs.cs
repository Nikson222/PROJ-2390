using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using UnityEngine;

namespace CodeBase.Gameplay.PatchPuzzle.Views
{
    public sealed class PatchPuzzleSceneMonoRefs : MonoBehaviour, IPatchPuzzleViewFactorySettings
    {
        [SerializeField] private RectTransform _gridParent;
        [SerializeField] private RectTransform _anchorsParent;

        [SerializeField] private PatchGridView _gridPrefab;
        [SerializeField] private PatchAnchorView _anchorPrefab;

        public RectTransform GridParent => _gridParent;
        public RectTransform AnchorsParent => _anchorsParent;

        public PatchGridView GridPrefab => _gridPrefab;
        public PatchAnchorView AnchorPrefab => _anchorPrefab;

        private void Awake()
        {
            if (_gridParent == null)
                throw new ArgumentNullException(nameof(_gridParent));

            if (_anchorsParent == null)
                throw new ArgumentNullException(nameof(_anchorsParent));

            if (_gridPrefab == null)
                throw new ArgumentNullException(nameof(_gridPrefab));

            if (_anchorPrefab == null)
                throw new ArgumentNullException(nameof(_anchorPrefab));
        }
    }
}