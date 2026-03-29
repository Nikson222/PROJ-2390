using _Game.LoadingCurtain;
using UnityEngine;

namespace _Game._Scripts._Infrastructure.MonoRefs
{
    public sealed class ProjectContextRefs : MonoBehaviour, IAudioSources, IUICanvasRoot
    {
        [Header("UI")]
        [SerializeField] private Canvas _uiCanvas;

        [Header("Popups")]
        [SerializeField] private RectTransform _popupCanvasRoot;

        [Header("Audio")]
        [SerializeField] private AudioSource _soundSource;
        [SerializeField] private AudioSource _musicSource;

        [Header("Infrastructure")]
        [SerializeField] private global::_Game._Scripts._Infrastructure.Services.CoroutineRunner _coroutineRunner;
        [SerializeField] private Curtain _curtain;

        public Canvas UICanvas => _uiCanvas;
        public Transform UICanvasTransform => _uiCanvas != null ? _uiCanvas.transform : null;

        public RectTransform PopupCanvasRoot => _popupCanvasRoot;

        public AudioSource SoundSource => _soundSource;
        public AudioSource MusicSource => _musicSource;

        public global::_Game._Scripts._Infrastructure.Services.CoroutineRunner CoroutineRunner => _coroutineRunner;
        public Curtain Curtain => _curtain;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);

            if (_musicSource != null)
                _musicSource.loop = true;
        }
    }
}