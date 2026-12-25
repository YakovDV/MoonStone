using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "SOInstaller", menuName = "Installers/SOInstaller")]
public class SOInstaller : ScriptableObjectInstaller<SOInstaller>
{
    [SerializeField] private CameraMover _cameraMoverPrefab;
    [SerializeField] private SpatialSFXPlayer _spatialSFXPlayer;
    [SerializeField] private LevelPopulation _levelPopulationPrefab;

    public override void InstallBindings()
    {
        Container.Bind<LevelPopulation>().FromComponentInNewPrefab(_levelPopulationPrefab).AsSingle();
        Container.Bind<CameraMover>().FromComponentInNewPrefab(_cameraMoverPrefab).AsSingle().NonLazy();

        BindAudio();
        BindRover();
    }

    private void BindRover()
    {
        Container.Bind<Rover>().FromMethod(CreateRover).AsSingle();

        Container.Bind<ResourceStorage>().FromResolveGetter<Rover>(r => r.GetComponentInChildren<ResourceStorage>(true)).AsCached();

        Container.Bind<ResourceCollector>().FromResolveGetter<Rover>(r => r.GetComponentInChildren<ResourceCollector>(true)).AsCached();

        Container.Bind<MoneyCollector>().FromResolveGetter<Rover>(r => r.GetComponentInChildren<MoneyCollector>(true)).AsCached();
    }

    private Rover CreateRover(InjectContext context)
    {
        RoverSpawnPoint point = context.Container.Resolve<RoverSpawnPoint>();

        return context.Container.InstantiatePrefabForComponent<Rover>(point.Prefab, point.transform.position, point.transform.rotation, null);
    }

    private void BindAudio()
    {
        Container.Bind<SpatialSFXPlayer>().FromComponentInNewPrefab(_spatialSFXPlayer).UnderTransformGroup("Audio").AsSingle().NonLazy();
    }
}