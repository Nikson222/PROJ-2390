using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using _Game._Scripts._Infrastructure.Configs;
using _Game._Scripts._Infrastructure.SceneManagement;
using _Game._Scripts._Infrastructure.Services;
using _Game._Scripts._Infrastructure.UI.Base;
using Zenject;

namespace CodeBase.Gameplay.PatchPuzzle.Controllers
{
    public sealed class PatchPuzzleGameOverController : IInitializable, IDisposable
    {
        private readonly PatchPuzzleController _puzzleController;
        private readonly UIPanelService _uiPanelService;
        private readonly SceneLoader _sceneLoader;
        private readonly AudioService _audioService;
        private readonly GamePauseService _pauseService;

        private IPatchPuzzleGameOverPanel _panel;

        public PatchPuzzleGameOverController(
            PatchPuzzleController puzzleController,
            UIPanelService uiPanelService,
            SceneLoader sceneLoader,
            AudioService audioService,
            GamePauseService pauseService)
        {
            _puzzleController = puzzleController;
            _uiPanelService = uiPanelService;
            _sceneLoader = sceneLoader;
            _audioService = audioService;
            _pauseService = pauseService;
        }

        public void Initialize()
        {
            _puzzleController.OnSolved += OnSolved;

            _uiPanelService.OnPanelOpened += OnPanelOpened;
            _uiPanelService.OnPanelClosed += OnPanelClosed;

            TryResolvePanelAndSubscribe();
        }

        public void Dispose()
        {
            _puzzleController.OnSolved -= OnSolved;

            _uiPanelService.OnPanelOpened -= OnPanelOpened;
            _uiPanelService.OnPanelClosed -= OnPanelClosed;

            UnsubscribeFromPanel();
        }

        private void OnSolved()
        {
            _audioService.PlaySound(SoundType.PatchWin);
            _uiPanelService.Open(PanelType.GameOver);
        }

        private void OnPanelOpened(PanelType type)
        {
            if (type != PanelType.GameOver)
                return;

            _pauseService.RequestPause();
            TryResolvePanelAndSubscribe();
        }

        private void OnPanelClosed(PanelType type)
        {
            if (type != PanelType.GameOver)
                return;

            _pauseService.ReleasePause();
        }

        private void TryResolvePanelAndSubscribe()
        {
            if (_panel != null)
                return;

            if (!_uiPanelService.TryGetPanel<IPatchPuzzleGameOverPanel>(PanelType.GameOver, out IPatchPuzzleGameOverPanel panel))
                return;

            _panel = panel;
            _panel.RestartClicked += OnRestartClicked;
            _panel.MenuClicked += OnMenuClicked;
        }

        private void UnsubscribeFromPanel()
        {
            if (_panel == null)
                return;

            _panel.RestartClicked -= OnRestartClicked;
            _panel.MenuClicked -= OnMenuClicked;
            _panel = null;
        }

        private void OnRestartClicked()
        {
            _audioService.PlaySound(SoundType.ButtonClick);
            _uiPanelService.Close(PanelType.GameOver);

            _sceneLoader.Load("LevelScene", () =>
            {
                _pauseService.ForceResume();
            });
        }

        private void OnMenuClicked()
        {
            _audioService.PlaySound(SoundType.ButtonClick);
            _uiPanelService.Close(PanelType.GameOver);

            _sceneLoader.Load("White", () =>
            {
                _pauseService.ForceResume();
            });
        }
    }
}
