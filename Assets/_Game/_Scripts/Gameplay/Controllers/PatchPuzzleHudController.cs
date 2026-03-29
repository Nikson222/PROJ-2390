using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using Zenject;

namespace CodeBase.Gameplay.PatchPuzzle.Controllers
{
    public sealed class PatchPuzzleHudController : IInitializable, IDisposable
    {
        private readonly IPatchPuzzleHudView _view;
        private readonly PatchPuzzleController _puzzleController;

        public PatchPuzzleHudController(IPatchPuzzleHudView view, PatchPuzzleController puzzleController)
        {
            _view = view;
            _puzzleController = puzzleController;
        }

        public void Initialize()
        {
            _view.SetShuffleInteractable(true);

            _view.ShuffleClicked += OnShuffleClicked;
            _puzzleController.ShuffleStateChanged += OnShuffleStateChanged;
        }

        public void Dispose()
        {
            _view.ShuffleClicked -= OnShuffleClicked;
            _puzzleController.ShuffleStateChanged -= OnShuffleStateChanged;
        }

        private void OnShuffleClicked()
        {
            _puzzleController.Shuffle();
        }

        private void OnShuffleStateChanged(bool isShuffling)
        {
            _view.SetShuffleInteractable(!isShuffling);
        }
    }
}