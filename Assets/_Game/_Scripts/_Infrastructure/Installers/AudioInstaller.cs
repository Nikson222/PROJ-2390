using _Game._Scripts._Infrastructure.Configs;
using _Game._Scripts._Infrastructure.Services;
using UnityEngine;
using Zenject;

namespace _Game._Scripts._Infrastructure.Installers
{
    public class AudioInstaller : MonoInstaller
    {
        [SerializeField] private AudioConfig _audioConfig;

        public override void InstallBindings()
        {
            BindConfig();
            BindServices();
        }

        private void BindConfig()
        {
            if (_audioConfig == null)
                throw new System.ArgumentNullException(nameof(_audioConfig));

            Container.Bind<AudioConfig>().FromInstance(_audioConfig).AsSingle();
        }

        private void BindServices()
        {
            Container.BindInterfacesAndSelfTo<AudioService>().AsSingle();
        }
    }
}