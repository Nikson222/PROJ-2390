using System;
using UnityEngine;
using Zenject;
using _Game._Scripts._Infrastructure.MonoRefs;
using _Game._Scripts._Infrastructure.Services;

namespace _Game._Scripts._Infrastructure.Installers
{
    public sealed class PopupInstaller : MonoInstaller
    {
        [SerializeField] private PopupCanvasRoot _popupCanvasRootPrefab;
        [SerializeField] private PopupText _popupTextPrefab;

        public override void InstallBindings()
        {
            PopupCanvasRoot popupRoot = CreateAndBindPopupRoot();

            BindPool(popupRoot.Root);
            BindService();
        }

        private PopupCanvasRoot CreateAndBindPopupRoot()
        {
            if (_popupCanvasRootPrefab == null)
                throw new ArgumentNullException(nameof(_popupCanvasRootPrefab));

            PopupCanvasRoot popupRoot = Container.InstantiatePrefabForComponent<PopupCanvasRoot>(_popupCanvasRootPrefab);

            GameObject rootGo = popupRoot.transform.root.gameObject;
            DontDestroyOnLoad(rootGo);

            Container
                .BindInterfacesAndSelfTo<PopupCanvasRoot>()
                .FromInstance(popupRoot)
                .AsSingle();

            return popupRoot;
        }

        private void BindPool(RectTransform under)
        {
            if (_popupTextPrefab == null)
                throw new ArgumentNullException(nameof(_popupTextPrefab));

            Container
                .BindMemoryPool<PopupText, PopupText.Pool>()
                .WithInitialSize(10)
                .FromComponentInNewPrefab(_popupTextPrefab)
                .UnderTransform(under);
        }

        private void BindService()
        {
            Container
                .BindInterfacesAndSelfTo<PopupTextService>()
                .AsSingle();
        }
    }
}