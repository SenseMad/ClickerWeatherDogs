using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
  [SerializeField] private ClickerConfig _clickerConfig;

  public override void InstallBindings()
  {
    Container.BindInstance(_clickerConfig).AsSingle();

    Container.Bind<IWalletService>().To<WalletService>().AsSingle();
    Container.Bind<IEnergyService>().To<EnergyService>().AsSingle();

    Container.Bind<IRequestQueue>().To<RequestQueue>().FromNewComponentOnNewGameObject().AsSingle();

    Container.Bind<ClickerController>().FromNewComponentOnNewGameObject().AsSingle();
    Container.Bind<WeatherController>().FromNewComponentOnNewGameObject().AsSingle();
    Container.Bind<DogsController>().FromNewComponentOnNewGameObject().AsSingle();

    Container.Bind<ClickerUIManager>().FromComponentInHierarchy().AsSingle();
    Container.Bind<WeatherUIManager>().FromComponentInHierarchy().AsSingle();
    Container.Bind<DogsUIManager>().FromComponentInHierarchy().AsSingle();

    Container.BindMemoryPool<CoinView, CoinView.Pool>()
      .WithInitialSize(15)
      .FromComponentInNewPrefab(_clickerConfig.ClickCoinPrefab)
      .UnderTransformGroup("CoinsPool");

    Container.BindMemoryPool<AudioSource, AudioSourcePool>()
      .WithInitialSize(15)
      .FromComponentInNewPrefab(_clickerConfig.ClickSoundPrefab)
      .UnderTransformGroup("AudioPool");

    Container.BindMemoryPool<ParticleSystem, ParticleSystemPool>()
      .WithInitialSize(15).FromComponentInNewPrefab(_clickerConfig.ClickParticlePrefab)
      .UnderTransformGroup("ParticlesPool");
  }
}