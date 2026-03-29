using System;
using CodeBase.Gameplay.PatchPuzzle.Configs;
using CodeBase.Gameplay.PatchPuzzle.Controllers;
using CodeBase.Gameplay.PatchPuzzle.Factories;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using CodeBase.Gameplay.PatchPuzzle.Services;
using CodeBase.Gameplay.PatchPuzzle.Views;
using Zenject;

namespace CodeBase.Gameplay.PatchPuzzle.Installers
{
    public sealed class PatchPuzzleInstaller : MonoInstaller
    {
        [UnityEngine.SerializeField] private PatchPuzzleSceneMonoRefs _sceneRefs;
        [UnityEngine.SerializeField] private PatchPuzzleHudView _hudView;
        [UnityEngine.SerializeField] private PatchPuzzleGenerationConfig _generationConfig;

        public override void InstallBindings()
        {
            BindConfigs();
            BindMonoRefs();
            BindModels();
            BindServices();
            BindFactories();
            BindControllers();
        }

        private void BindConfigs()
        {
            if (_generationConfig == null)
                throw new ArgumentNullException(nameof(_generationConfig));

            Container.Bind<PatchPuzzleGenerationConfig>().FromInstance(_generationConfig).AsSingle();
        }

        private void BindMonoRefs()
        {
            if (_sceneRefs == null)
                throw new ArgumentNullException(nameof(_sceneRefs));

            Container
                .BindInterfacesAndSelfTo<PatchPuzzleSceneMonoRefs>()
                .FromInstance(_sceneRefs)
                .AsSingle();

            if (_hudView == null)
                throw new ArgumentNullException(nameof(_hudView));

            Container
                .BindInterfacesAndSelfTo<PatchPuzzleHudView>()
                .FromInstance(_hudView)
                .AsSingle();
        }

        private void BindModels()
        {
            Container.BindInterfacesAndSelfTo<PatchPuzzleModelProvider>().AsSingle();
        }

        private void BindServices()
        {
            Container.BindInterfacesAndSelfTo<PatchPlacementService>().AsSingle();
            Container.BindInterfacesAndSelfTo<PatchPuzzleLevelGenerator>().AsSingle();
        }

        private void BindFactories()
        {
            Container.Bind<IPatchPuzzleViewFactory>().To<PatchPuzzleViewFactory>().AsSingle();
        }

        private void BindControllers()
        {
            Container.BindInterfacesAndSelfTo<PatchPuzzleController>().AsSingle();
            Container.BindInterfacesAndSelfTo<PatchPuzzleHudController>().AsSingle();
            Container.BindInterfacesAndSelfTo<PatchPuzzleGameOverController>().AsSingle();
        }
    }
}
