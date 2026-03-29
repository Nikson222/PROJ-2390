using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using _Game._Scripts._Infrastructure.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Gameplay.PatchPuzzle.Views
{
    public sealed class PatchPuzzleGameOverPanel : AnimatedPanel, IPatchPuzzleGameOverPanel
    {
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _menuButton;

        public event Action RestartClicked;
        public event Action MenuClicked;

        protected override void Awake()
        {
            _useUnscaledTime = true;
            base.Awake();
        }

        private void OnEnable()
        {
            if (_restartButton != null)
                _restartButton.onClick.AddListener(OnRestartClicked);

            if (_menuButton != null)
                _menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void OnDisable()
        {
            if (_restartButton != null)
                _restartButton.onClick.RemoveListener(OnRestartClicked);

            if (_menuButton != null)
                _menuButton.onClick.RemoveListener(OnMenuClicked);
        }

        private void OnRestartClicked()
        {
            RestartClicked?.Invoke();
        }

        private void OnMenuClicked()
        {
            MenuClicked?.Invoke();
        }
    }
}