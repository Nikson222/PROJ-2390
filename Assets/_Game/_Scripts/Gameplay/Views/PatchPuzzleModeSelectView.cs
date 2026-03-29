using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Gameplay.PatchPuzzle.Views
{
    public sealed class PatchPuzzleModeSelectView : MonoBehaviour, IPatchPuzzleModeSelectView
    {
        [Header("Buttons")]
        [SerializeField] private Button _size4Button;
        [SerializeField] private Button _size8Button;
        [SerializeField] private Button _size12Button;

        [Header("Visual")]
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _selectedColor = new Color(1f, 0.85f, 0.2f, 1f);

        [SerializeField] private float _selectedScale = 1.12f;
        [SerializeField] private float _scaleDuration = 0.12f;
        [SerializeField] private float _punchStrength = 0.12f;
        [SerializeField] private float _punchDuration = 0.18f;

        private RectTransform _rt4;
        private RectTransform _rt8;
        private RectTransform _rt12;

        private Vector3 _baseScale4;
        private Vector3 _baseScale8;
        private Vector3 _baseScale12;

        public event Action Size4Clicked;
        public event Action Size8Clicked;
        public event Action Size12Clicked;

        private void Awake()
        {
            _rt4 = _size4Button != null ? _size4Button.transform as RectTransform : null;
            _rt8 = _size8Button != null ? _size8Button.transform as RectTransform : null;
            _rt12 = _size12Button != null ? _size12Button.transform as RectTransform : null;

            _baseScale4 = _rt4 != null ? _rt4.localScale : Vector3.one;
            _baseScale8 = _rt8 != null ? _rt8.localScale : Vector3.one;
            _baseScale12 = _rt12 != null ? _rt12.localScale : Vector3.one;
        }

        private void OnEnable()
        {
            if (_size4Button != null)
                _size4Button.onClick.AddListener(OnSize4);

            if (_size8Button != null)
                _size8Button.onClick.AddListener(OnSize8);

            if (_size12Button != null)
                _size12Button.onClick.AddListener(OnSize12);
        }

        private void OnDisable()
        {
            if (_size4Button != null)
                _size4Button.onClick.RemoveListener(OnSize4);

            if (_size8Button != null)
                _size8Button.onClick.RemoveListener(OnSize8);

            if (_size12Button != null)
                _size12Button.onClick.RemoveListener(OnSize12);
        }

        public void SetSelectedSize(int size, bool animate)
        {
            ApplyButtonState(_size4Button, _rt4, _baseScale4, size == 6, animate);
            ApplyButtonState(_size8Button, _rt8, _baseScale8, size == 8, animate);
            ApplyButtonState(_size12Button, _rt12, _baseScale12, size == 10, animate);
        }

        private void ApplyButtonState(Button button, RectTransform rt, Vector3 baseScale, bool selected, bool animate)
        {
            if (button == null)
                return;

            Graphic graphic = button.targetGraphic;
            if (graphic != null)
                graphic.color = selected ? _selectedColor : _normalColor;

            if (rt == null)
                return;

            rt.DOKill(false);

            Vector3 targetScale = selected ? (baseScale * _selectedScale) : baseScale;

            if (!animate)
            {
                rt.localScale = targetScale;
                return;
            }

            rt
                .DOScale(targetScale, _scaleDuration)
                .SetEase(Ease.OutBack);

            if (selected)
            {
                rt
                    .DOPunchScale(new Vector3(_punchStrength, _punchStrength, 0f), _punchDuration, 6, 0.8f)
                    .SetEase(Ease.OutQuad);
            }
        }

        private void OnSize4()
        {
            Size4Clicked?.Invoke();
        }

        private void OnSize8()
        {
            Size8Clicked?.Invoke();
        }

        private void OnSize12()
        {
            Size12Clicked?.Invoke();
        }
    }
}
