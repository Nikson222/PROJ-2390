using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using _Game._Scripts._Infrastructure.Services;
using Zenject;

namespace CodeBase.Gameplay.PatchPuzzle.Controllers
{
    public sealed class PatchPuzzleModeSelectController : IInitializable, IDisposable
    {
        private readonly IPatchPuzzleModeSelectView _view;
        private readonly IPatchPuzzleRunSettings _runSettings;

        public PatchPuzzleModeSelectController(
            IPatchPuzzleModeSelectView view,
            IPatchPuzzleRunSettings runSettings)
        {
            _view = view;
            _runSettings = runSettings;
        }

        public void Initialize()
        {
            _view.SetSelectedSize(_runSettings.GridSize, false);

            _view.Size4Clicked += OnSize4;
            _view.Size8Clicked += OnSize8;
            _view.Size12Clicked += OnSize12;
        }

        public void Dispose()
        {
            _view.Size4Clicked -= OnSize4;
            _view.Size8Clicked -= OnSize8;
            _view.Size12Clicked -= OnSize12;
        }

        private void OnSize4()
        {
            SetMode(6);
        }

        private void OnSize8()
        {
            SetMode(8);
        }

        private void OnSize12()
        {
            SetMode(10);
        }

        private void SetMode(int size)
        {
            if (_runSettings.GridSize == size)
            {
                _view.SetSelectedSize(size, true);
                return;
            }

            _runSettings.SetGridSize(size);
            _view.SetSelectedSize(size, true);
        }
    }
}