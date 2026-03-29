using System;
using DG.Tweening;
using UnityEngine;

namespace _Game._Scripts._Infrastructure.UI.Base
{
    [RequireComponent(typeof(PanelRootRef))]
    public abstract class AnimatedPanel : MonoBehaviour, IPanel
    {
        [SerializeField] protected RectTransform _rectTransform;
        [SerializeField] protected float _animationTime = 0.15f;
        [SerializeField] protected bool _useUnscaledTime;

        protected Vector3 _initialScale;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();
        }
#endif

        protected virtual void Awake()
        {
            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();

            _initialScale = _rectTransform != null ? _rectTransform.localScale : Vector3.one;
        }

        public virtual void Open()
        {
            gameObject.SetActive(true);

            if (_rectTransform == null)
                return;

            _rectTransform.localScale = Vector3.zero;
            _rectTransform
                .DOScale(_initialScale, _animationTime)
                .SetEase(Ease.OutBack)
                .SetUpdate(_useUnscaledTime);
        }

        public virtual void Close(Action onClosed = null)
        {
            if (_rectTransform == null)
            {
                gameObject.SetActive(false);
                onClosed?.Invoke();
                return;
            }

            _rectTransform
                .DOScale(Vector3.zero, _animationTime)
                .SetEase(Ease.InBack)
                .SetUpdate(_useUnscaledTime)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    onClosed?.Invoke();
                });
        }
    }
}