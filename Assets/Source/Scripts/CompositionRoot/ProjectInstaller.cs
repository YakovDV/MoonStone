using UnityEngine;
using UnityEngine.Audio;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioSettingsSaveData _audioSettingsSaveData;
    [SerializeField] private UpgradeData _initialUpgradeData;

    [SerializeField] private MusicPlayer _musicPlayer;
    [SerializeField] private SFXPlayer _sfxPlayer;

    [SerializeField] private SceneCatalog _sceneCatalog;
    [SerializeField] private ScreenFader _sceneFader;

    [SerializeField] private LocalizationTable _table;
    [SerializeField] private YgLanguageBridge _ygLanguageBridge;

    public override void InstallBindings()
    {
        Container.Bind<ISaveStorage>().To<YgSaveStorage>().AsSingle();
        Container.Bind<SaveService>().AsSingle().WithArguments(new GameSaveData(0, 0, _initialUpgradeData, new(), new()), new SettingsSaveData(_audioSettingsSaveData));
        Container.BindInterfacesAndSelfTo<YgSaveSynchronizer>().AsSingle();

        Container.Bind<AudioVolumeSettings>().AsSingle().WithArguments(_audioMixer);
        Container.Bind<SettingsInitializer>().AsSingle();

        Container.Bind<MusicPlayer>().FromComponentInNewPrefab(_musicPlayer).AsSingle().NonLazy();
        Container.Bind<SFXPlayer>().FromComponentInNewPrefab(_sfxPlayer).AsSingle().NonLazy();

        Container.BindInstance(_sceneCatalog);
        Container.BindInstance(_sceneFader);
        Container.Bind<SceneNavigator>().AsSingle();

        Container.Bind<Wallet>().AsSingle();

        Debug.Log($"ProjectInstaller: SceneCatalog = {_sceneCatalog}");

        Container.BindInstance(_table);
        Container.Bind<LocalizationService>().AsSingle().NonLazy();
        Container.Bind<YgLanguageBridge>().FromComponentInNewPrefab(_ygLanguageBridge).AsSingle().NonLazy();
    }
}