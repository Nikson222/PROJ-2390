using System;
using System.Collections;
using _Game._Scripts._Infrastructure.MonoRefs;
using UnityEngine;
using UnityEngine.UI;

namespace _Game.LoadingCurtain
{
    public class Curtain : MonoBehaviour, ICurtainView
    {
        private const string IsLoadingParam = "IsLoading";
        private const string IsCurtainProcessParam = "IsCurtainProcess";
        private const string LoadingBaseText = "LOADING";

        [SerializeField] private Animator _animator;
        [SerializeField] private Text _loadingText;
        [SerializeField] private float _dotUpdateTime = 0.5f;

        private Coroutine _loadingDotsCoroutine;
        private bool _isAnimatingDots;

        private Coroutine _loadingCoroutine;

        private void Awake()
        {
            if (_animator == null)
                _animator = GetComponent<Animator>();

            if (_animator != null)
                _animator.updateMode = AnimatorUpdateMode.UnscaledTime;

            GameObject rootGo = transform.root.gameObject;
            DontDestroyOnLoad(rootGo);

            HideInstant();
        }

        public void Open(Action onLoaded = null, float fakeDelay = 1f)
        {
            StopAllRunning();
            _loadingCoroutine = StartCoroutine(LoadingRoutine(true, onLoaded, fakeDelay));
        }

        public void Close(Action onLoaded = null)
        {
            StopAllRunning();
            _loadingCoroutine = StartCoroutine(LoadingRoutine(false, onLoaded, 0f));
        }

        private IEnumerator LoadingRoutine(bool isOpen, Action callback, float fakeDelay)
        {
            if (_animator != null)
            {
                _animator.SetBool(IsLoadingParam, isOpen);
                _animator.SetBool(IsCurtainProcessParam, true);
                _animator.Update(0f);
            }

            yield return null;

            float clipLength = GetActiveClipLength();

            if (isOpen)
            {
                _isAnimatingDots = true;
                _loadingDotsCoroutine = StartCoroutine(AnimateLoadingDots());
            }
            else
            {
                StopDotsAndResetText();
            }

            if (clipLength > 0f)
                yield return new WaitForSecondsRealtime(clipLength);

            if (fakeDelay > 0f)
                yield return new WaitForSecondsRealtime(fakeDelay);

            if (_animator != null)
                _animator.SetBool(IsCurtainProcessParam, false);

            callback?.Invoke();
        }

        private float GetActiveClipLength()
        {
            if (_animator == null)
                return 0f;

            if (_animator.IsInTransition(0))
            {
                AnimatorClipInfo[] nextClips = _animator.GetNextAnimatorClipInfo(0);

                if (nextClips != null && nextClips.Length > 0 && nextClips[0].clip != null)
                    return nextClips[0].clip.length;
            }

            AnimatorClipInfo[] currentClips = _animator.GetCurrentAnimatorClipInfo(0);

            if (currentClips != null && currentClips.Length > 0 && currentClips[0].clip != null)
                return currentClips[0].clip.length;

            return 0f;
        }

        private IEnumerator AnimateLoadingDots()
        {
            int dotCount = 0;
            int dotTargetCount = 3;

            while (_isAnimatingDots)
            {
                if (_loadingText != null)
                    _loadingText.text = LoadingBaseText + new string('.', dotCount);

                dotCount = (dotCount + 1) % (dotTargetCount + 1);

                yield return new WaitForSecondsRealtime(_dotUpdateTime);
            }
        }

        private void HideInstant()
        {
            StopAllRunning();

            if (_animator != null)
            {
                _animator.SetBool(IsLoadingParam, false);
                _animator.SetBool(IsCurtainProcessParam, false);
                _animator.Update(0f);
            }

            StopDotsAndResetText();
        }

        private void StopAllRunning()
        {
            if (_loadingCoroutine != null)
                StopCoroutine(_loadingCoroutine);

            _loadingCoroutine = null;

            if (_loadingDotsCoroutine != null)
                StopCoroutine(_loadingDotsCoroutine);

            _loadingDotsCoroutine = null;
            _isAnimatingDots = false;
        }

        private void StopDotsAndResetText()
        {
            _isAnimatingDots = false;

            if (_loadingText != null)
                _loadingText.text = LoadingBaseText;
        }
    }
}
