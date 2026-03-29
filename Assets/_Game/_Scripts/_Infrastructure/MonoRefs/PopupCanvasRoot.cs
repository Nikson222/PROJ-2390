using System;
using UnityEngine;

namespace _Game._Scripts._Infrastructure.MonoRefs
{
    public sealed class PopupCanvasRoot : MonoBehaviour, IPopupCanvasRoot
    {
        [SerializeField] private RectTransform _root;

        public RectTransform Root => _root;

        private void Awake()
        {
            if (_root == null)
                _root = transform as RectTransform;

            if (_root == null)
                throw new ArgumentNullException(nameof(_root));
        }
    }
}