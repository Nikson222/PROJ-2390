using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using NVector2 = System.Numerics.Vector2;
using NVector3 = System.Numerics.Vector3;
using NVector4 = System.Numerics.Vector4;

namespace CodeBase.Gameplay.PatchPuzzle.Views
{
    public sealed class PatchAnchorView : MonoBehaviour, IPatchAnchorView, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private int _patchId = 1;
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private Image _background;
        [SerializeField] private TMP_Text _label;

        private Camera _uiCamera;
        private readonly Vector3[] _corners = new Vector3[4];
        private CanvasGroup _canvasGroup;

        public int PatchId => _patchId;

        public NVector3 WorldPosition
        {
            get
            {
                Vector3 pos = _rectTransform != null ? _rectTransform.position : transform.position;
                return new NVector3(pos.x, pos.y, pos.z);
            }
        }

        public NVector2 ScreenPosition
        {
            get
            {
                if (_rectTransform == null)
                    return new NVector2(0f, 0f);

                Vector3 center = GetWorldCenter(_rectTransform);
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(_uiCamera, center);
                return new NVector2(screen.x, screen.y);
            }
        }

        public event Action<int, NVector2> PointerDown;
        public event Action<int, NVector2> Drag;
        public event Action<int, NVector2> PointerUp;

        private void Awake()
        {
            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();

            if (_background == null)
                _background = GetComponent<Image>();

            if (_label == null)
                _label = GetComponentInChildren<TMP_Text>(true);

            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();

            if (_background != null)
                _background.raycastTarget = true;

            if (_rectTransform != null)
            {
                _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                _rectTransform.pivot = new Vector2(0.5f, 0.5f);
            }

            ResolveUICamera();
        }

        public void Setup(int patchId, string labelText)
        {
            _patchId = patchId;
            SetLabel(labelText);
        }

        public void SetLabel(string labelText)
        {
            if (_label != null)
                _label.text = labelText;
        }

        public void SetWorldPosition(NVector3 worldPosition)
        {
            if (_rectTransform == null)
                return;

            _rectTransform.position = new Vector3(worldPosition.X, worldPosition.Y, worldPosition.Z);
        }

        public void SetSize(NVector2 size)
        {
            if (_rectTransform == null)
                return;

            _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.X);
            _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.Y);
        }

        public void SetColor(NVector4 rgba)
        {
            if (_background == null)
                return;

            _background.color = new Color(rgba.X, rgba.Y, rgba.Z, rgba.W);
        }

        public void SetAlpha(float alpha)
        {
            if (_canvasGroup == null)
                return;

            _canvasGroup.DOKill(false);
            _canvasGroup.alpha = Mathf.Clamp01(alpha);
        }

        public void AnimateFade(float targetAlpha, float duration, Action onComplete)
        {
            if (_canvasGroup == null)
            {
                onComplete?.Invoke();
                return;
            }

            _canvasGroup.DOKill(false);

            _canvasGroup
                .DOFade(Mathf.Clamp01(targetAlpha), duration)
                .SetEase(Ease.Linear)
                .OnComplete(() => onComplete?.Invoke());
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Vector2 p = eventData.position;
            PointerDown?.Invoke(_patchId, new NVector2(p.x, p.y));
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 p = eventData.position;
            Drag?.Invoke(_patchId, new NVector2(p.x, p.y));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Vector2 p = eventData.position;
            PointerUp?.Invoke(_patchId, new NVector2(p.x, p.y));
        }

        private void ResolveUICamera()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                _uiCamera = Camera.main;
                return;
            }

            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                _uiCamera = null;
                return;
            }

            if (canvas.worldCamera != null)
            {
                _uiCamera = canvas.worldCamera;
                return;
            }

            _uiCamera = Camera.main;
        }

        private Vector3 GetWorldCenter(RectTransform rt)
        {
            rt.GetWorldCorners(_corners);
            return (_corners[0] + _corners[2]) * 0.5f;
        }
    }
}
