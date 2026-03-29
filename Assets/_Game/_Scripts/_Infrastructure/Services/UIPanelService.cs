using System;
using System.Collections.Generic;
using _Game._Scripts._Infrastructure.Configs;
using _Game._Scripts._Infrastructure.MonoRefs;
using _Game._Scripts._Infrastructure.UI.Base;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace _Game._Scripts._Infrastructure.Services
{
    public class UIPanelService : IInitializable, IDisposable
    {
        private readonly DiContainer _container;
        private readonly Transform _canvasTransform;
        private readonly UIPanelConfig _config;

        private readonly Dictionary<PanelType, IPanel> _instances = new Dictionary<PanelType, IPanel>();
        private readonly List<GameObject> _instantiatedRoots = new List<GameObject>();

        public event Action<PanelType> OnPanelOpened;
        public event Action<PanelType> OnPanelClosed;

        public UIPanelService(DiContainer container, IUICanvasRoot canvasRoot, UIPanelConfig config)
        {
            _container = container;
            _canvasTransform = canvasRoot.UICanvasTransform;
            _config = config;
        }

        public void Initialize()
        {
            InitializeForScene(SceneManager.GetActiveScene().name);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public bool TryGetPanel<T>(PanelType type, out T panel) where T : class
        {
            panel = null;

            if (!_instances.TryGetValue(type, out IPanel instance))
                return false;

            panel = instance as T;
            return panel != null;
        }

        public void Open(PanelType type)
        {
            if (!_instances.TryGetValue(type, out IPanel panel))
                return;

            panel.Open();
            OnPanelOpened?.Invoke(type);
        }

        public void Close(PanelType type)
        {
            if (!_instances.TryGetValue(type, out IPanel panel))
                return;

            panel.Close(() => OnPanelClosed?.Invoke(type));
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Cleanup();
            InitializeForScene(scene.name);
        }

        private void InitializeForScene(string sceneName)
        {
            if (_canvasTransform == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("UIPanelService: Canvas root is null. Check ProjectContextRefs._uiCanvas.");
#endif
                return;
            }

            if (_config == null || _config.PanelEntries == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("UIPanelService: Config is null or empty.");
#endif
                return;
            }

            string activeSceneName = sceneName != null ? sceneName.Trim() : string.Empty;
            int spawned = 0;

            for (int i = 0; i < _config.PanelEntries.Count; i++)
            {
                UIPanelConfig.PanelEntry entry = _config.PanelEntries[i];
                if (entry == null)
                    continue;

                if (entry.PanelPrefab == null)
                    continue;

                string entrySceneName = entry.SceneName != null ? entry.SceneName.Trim() : string.Empty;
                if (!entrySceneName.Equals(activeSceneName, StringComparison.OrdinalIgnoreCase))
                    continue;

                PanelRootRef root = _container.InstantiatePrefabForComponent<PanelRootRef>(entry.PanelPrefab, _canvasTransform);
                if (root == null)
                    continue;

                _container.InjectGameObject(root.gameObject);

                IPanel panel = root.Panel;
                GameObject panelObject = root.PanelGameObject;

                if (panel == null || panelObject == null)
                {
#if UNITY_EDITOR
                    Debug.LogWarning("UIPanelService: PanelRootRef has no panel assigned: " + entry.PanelPrefab.name);
#endif
                    UnityEngine.Object.Destroy(root.gameObject);
                    continue;
                }

                _instances[entry.PanelType] = panel;
                _instantiatedRoots.Add(root.gameObject);
                spawned++;

                if (entry.IsInitiallyOpen)
                {
                    panelObject.SetActive(true);
                    panel.Open();
                    OnPanelOpened?.Invoke(entry.PanelType);
                }
                else
                {
                    panelObject.SetActive(false);
                }
            }

#if UNITY_EDITOR
            if (spawned == 0)
                Debug.LogWarning("UIPanelService: No panels spawned for scene: " + activeSceneName);
#endif
        }

        private void Cleanup()
        {
            for (int i = 0; i < _instantiatedRoots.Count; i++)
            {
                GameObject go = _instantiatedRoots[i];
                if (go != null)
                    UnityEngine.Object.Destroy(go);
            }

            _instantiatedRoots.Clear();
            _instances.Clear();
        }

        public void Dispose()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Cleanup();
        }
    }
}
