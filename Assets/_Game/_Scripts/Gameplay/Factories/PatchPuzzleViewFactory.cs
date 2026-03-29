using System.Collections.Generic;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using CodeBase.Gameplay.PatchPuzzle.Models;
using CodeBase.Gameplay.PatchPuzzle.Views;
using Zenject;
using UnityEngine;

namespace CodeBase.Gameplay.PatchPuzzle.Factories
{
    public sealed class PatchPuzzleViewFactory : IPatchPuzzleViewFactory
    {
        private readonly DiContainer _container;
        private readonly IPatchPuzzleViewFactorySettings _settings;

        private PatchGridView _gridInstance;
        private readonly List<PatchAnchorView> _anchorInstances = new List<PatchAnchorView>();

        public PatchPuzzleViewFactory(DiContainer container, IPatchPuzzleViewFactorySettings settings)
        {
            _container = container;
            _settings = settings;
        }

        public PatchPuzzleRuntimeRefs Create(IReadOnlyCollection<PatchModel> patches)
        {
            Destroy();

            PatchGridView grid = _container.InstantiatePrefabForComponent<PatchGridView>(_settings.GridPrefab, _settings.GridParent);
            _gridInstance = grid;

            List<IPatchAnchorView> anchors = new List<IPatchAnchorView>();

            foreach (PatchModel patch in patches)
            {
                PatchAnchorView anchor = _container.InstantiatePrefabForComponent<PatchAnchorView>(_settings.AnchorPrefab, _settings.AnchorsParent);
                anchor.Setup(patch.PatchId, patch.Area.ToString());

                _anchorInstances.Add(anchor);
                anchors.Add(anchor);
            }

            return new PatchPuzzleRuntimeRefs(_gridInstance, anchors);
        }

        public void Destroy()
        {
            if (_gridInstance != null)
            {
                Object.Destroy(_gridInstance.gameObject);
                _gridInstance = null;
            }

            for (int i = 0; i < _anchorInstances.Count; i++)
            {
                PatchAnchorView anchor = _anchorInstances[i];
                if (anchor != null)
                    Object.Destroy(anchor.gameObject);
            }

            _anchorInstances.Clear();
        }
    }
}
