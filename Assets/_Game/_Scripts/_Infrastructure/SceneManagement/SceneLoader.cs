using System;
using System.Collections;
using _Game._Scripts._Infrastructure.MonoRefs;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Game._Scripts._Infrastructure.SceneManagement
{
    public class SceneLoader
    {
        private readonly ICoroutineRunner _coroutineRunner;
        private readonly ICurtainView _curtain;

        public SceneLoader(ICoroutineRunner coroutineRunner, ICurtainView curtain)
        {
            _coroutineRunner = coroutineRunner;
            _curtain = curtain;
        }

        public void Load(string sceneName, Action onLoaded = null, float fakeDelay = 1f)
        {
            _curtain.Open(() => StartLoadScene(sceneName, onLoaded), fakeDelay);
        }

        private void StartLoadScene(string sceneName, Action onLoaded = null)
        {
            _coroutineRunner.StartCoroutine(LoadScene(sceneName, onLoaded));
        }

        private IEnumerator LoadScene(string sceneName, Action onLoaded)
        {
            AsyncOperation waitLoadScene = SceneManager.LoadSceneAsync(sceneName);

            while (!waitLoadScene.isDone)
                yield return null;

            _curtain.Close(onLoaded);
        }
    }
}