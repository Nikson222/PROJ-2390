using System;
using _Game._Scripts._Infrastructure;
using _Game._Scripts._Infrastructure.MonoRefs;
using _Game._Scripts._Infrastructure.SceneManagement;
using _Game._Scripts._Infrastructure.Services;
using _Game._Scripts._Infrastructure.StateMachine;
using Zenject;

namespace _Game._Scripts._Infrastructure.Installers
{
    public class GameProjectInstaller : MonoInstaller
    {
        [UnityEngine.SerializeField] private ProjectContextRefs _refs;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_refs == null)
                _refs = GetComponent<ProjectContextRefs>();
        }
#endif

        public override void InstallBindings()
        {
            BindRefs();
            BindCoreServices();
        }

        private void BindRefs()
        {
            if (_refs == null)
                throw new ArgumentNullException(nameof(_refs), "ProjectContextRefs is not assigned. Assign it in the installer inspector (must be inside the same context prefab).");

            Container.BindInterfacesAndSelfTo<ProjectContextRefs>().FromInstance(_refs).AsSingle();

            if (_refs.CoroutineRunner == null)
                throw new ArgumentNullException(nameof(_refs.CoroutineRunner));

            if (_refs.Curtain == null)
                throw new ArgumentNullException(nameof(_refs.Curtain));

            Container.Bind<ICoroutineRunner>().FromInstance(_refs.CoroutineRunner).AsSingle();
            Container.Bind<ICurtainView>().FromInstance(_refs.Curtain).AsSingle();
        }

        private void BindCoreServices()
        {
            Container.Bind<GamePauseService>().AsSingle();
            Container.BindInterfacesAndSelfTo<SaveLoadService>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle();
            Container.BindInterfacesAndSelfTo<SceneLoader>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerProfile>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScoreCounter>().AsSingle();
        }
    }
}
