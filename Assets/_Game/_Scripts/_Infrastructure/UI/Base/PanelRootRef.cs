using UnityEngine;

namespace _Game._Scripts._Infrastructure.UI.Base
{
    public sealed class PanelRootRef : MonoBehaviour
    {
        [SerializeField] private AnimatedPanel _panel;

        public IPanel Panel => _panel;
        public GameObject PanelGameObject => _panel != null ? _panel.gameObject : null;

        public void SetPanelIfEmpty(AnimatedPanel panel)
        {
            if (_panel != null)
                return;

            _panel = panel;
        }

#if UNITY_EDITOR
        private void Reset()
        {
            TryAutoAssign();
        }

        private void OnValidate()
        {
            if (_panel == null)
                TryAutoAssign();
        }

        private void TryAutoAssign()
        {
            AnimatedPanel sameObject = GetComponent<AnimatedPanel>();
            if (sameObject != null)
            {
                _panel = sameObject;
                return;
            }

            AnimatedPanel child = GetComponentInChildren<AnimatedPanel>(true);
            if (child != null)
                _panel = child;
        }
#endif
    }
}