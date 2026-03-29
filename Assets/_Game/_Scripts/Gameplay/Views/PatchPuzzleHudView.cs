using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Gameplay.PatchPuzzle.Views
{
    public sealed class PatchPuzzleHudView : MonoBehaviour, IPatchPuzzleHudView
    {
        [SerializeField] private Button _shuffleButton;

        public event Action ShuffleClicked;

        private void OnEnable()
        {
            if (_shuffleButton != null)
                _shuffleButton.onClick.AddListener(OnShuffleClicked);
        }

        private void OnDisable()
        {
            if (_shuffleButton != null)
                _shuffleButton.onClick.RemoveListener(OnShuffleClicked);
        }

        public void SetShuffleInteractable(bool interactable)
        {
            if (_shuffleButton != null)
                _shuffleButton.interactable = interactable;
        }

        private void OnShuffleClicked()
        {
            ShuffleClicked?.Invoke();
        }
    }
}