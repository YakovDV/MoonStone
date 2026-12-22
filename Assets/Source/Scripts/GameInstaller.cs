using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private OrderConfig _orderConfig;
    [SerializeField] private PanelSwitcher _gameUIPrefab;

    public override void InstallBindings()
    {
        BindConfigurations();
        BindSceneComponents();
        BindGameSystems();
        BindUI();
    }

    private void BindConfigurations()
    {
        Container.BindInstance(_orderConfig);
    }

    private void BindSceneComponents()
    {
        Container.Bind<CameraMover>().FromComponentInHierarchy().AsSingle();
        Container.Bind<TerrainTrackMask>().FromComponentInHierarchy().AsSingle();

        Container.Bind<ResourceScatterZone>().FromComponentsInHierarchy().AsCached();
        Container.Bind<DepositSpawnZone>().FromComponentsInHierarchy().AsCached();
        Container.Bind<LevelPopulation>().FromComponentInHierarchy().AsSingle();

        Container.Bind<Rover>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ResourceStorage>().FromComponentInHierarchy().AsSingle();
        Container.Bind<RoverBase>().FromComponentInHierarchy().AsSingle();
        Container.Bind<MoneyCollector>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ResourceCollector>().FromComponentInHierarchy().AsSingle();
        Container.Bind<BaseMoneySpawner>().FromComponentInHierarchy().AsSingle();
    }

    private void BindGameSystems()
    {
        Container.BindInterfacesAndSelfTo<PlayerInputReader>().AsSingle();
        Container.Bind<VirtualInput>().AsSingle();
        Container.BindInstance(new Order(_orderConfig.TargetValue));
        Container.BindInterfacesAndSelfTo<ResourceDiscovery>().AsSingle();
        Container.BindInterfacesAndSelfTo<Game>().AsSingle();
    }

    private void BindUI()
    {
        Container.Bind(typeof(GamePresenter), typeof(PanelSwitcher), typeof(UpgradeShop)).FromComponentInNewPrefab(_gameUIPrefab).AsSingle().NonLazy();
    }
}
