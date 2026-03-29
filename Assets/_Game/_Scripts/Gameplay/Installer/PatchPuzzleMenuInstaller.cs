using System;
using CodeBase.Gameplay.PatchPuzzle.Controllers;
using CodeBase.Gameplay.PatchPuzzle.Views;
using UnityEngine;
using Zenject;

namespace CodeBase.Gameplay.PatchPuzzle.Installers
{
    public sealed class PatchPuzzleMenuInstaller : MonoInstaller
    {
        [SerializeField] private PatchPuzzleModeSelectView _modeSelectView;

        public override void InstallBindings()
        {
            if (_modeSelectView == null)
                throw new ArgumentNullException(nameof(_modeSelectView));

            Container
                .BindInterfacesAndSelfTo<PatchPuzzleModeSelectView>()
                .FromInstance(_modeSelectView)
                .AsSingle();

            Container.BindInterfacesAndSelfTo<PatchPuzzleModeSelectController>().AsSingle();
        }
    }
}