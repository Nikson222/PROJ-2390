using Zenject;

namespace _Game._Scripts._Infrastructure.Services
{
    public sealed class PatchPuzzleRunSettingsInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<PatchPuzzleRunSettings>().AsSingle();
        }
    }
}