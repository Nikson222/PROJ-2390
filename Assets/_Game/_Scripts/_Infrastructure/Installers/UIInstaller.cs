using System;
using _Game._Scripts._Infrastructure.Configs;
using _Game._Scripts._Infrastructure.Services;
using UnityEngine;
using Zenject;

namespace _Game._Scripts._Infrastructure.Installers
{
    public class UIInstaller : MonoInstaller
    {
        [SerializeField] private UIPanelConfig _uiPanelConfig;

        public override void InstallBindings()
        {
            BindConfig();
            BindServices();
        }

        private void BindConfig()
        {
            if (_uiPanelConfig == null)
                throw new ArgumentNullException(nameof(_uiPanelConfig));

            Container.Bind<UIPanelConfig>().FromInstance(_uiPanelConfig).AsSingle();
        }

        private void BindServices()
        {
            Container.BindInterfacesAndSelfTo<UIPanelService>().AsSingle();
        }
    }
}