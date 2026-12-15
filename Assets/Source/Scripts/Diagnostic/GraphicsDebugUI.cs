using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public sealed class GraphicsDebugUI : MonoBehaviour
{
    [SerializeField] private GraphicsDebugPanel _panel;

    [Header("Rendering")]
    [SerializeField] private Slider _renderScale;
    [SerializeField] private Toggle _hdr;
    [SerializeField] private Toggle _postProcessing;
    [SerializeField] private Toggle _bloom;

    [Header("Shadows")]
    [SerializeField] private Toggle _shadows;
    [SerializeField] private Toggle _softShadows;
    [SerializeField] private Slider _shadowDistance;

    [Header("Lighting")]
    [SerializeField] private Toggle _roverLight;

    [Header("Geometry")]
    [SerializeField] private Toggle _rover;
    [SerializeField] private Toggle _baseStation;
    [SerializeField] private Toggle _resources;
    [SerializeField] private Toggle _terrain;
    [SerializeField] private Slider _terrainPixelError;

    [Header("Performance")]
    [SerializeField] private Toggle _limitFPS;

    [SerializeField] private Toggle _standardTerrainMaterial;
    [SerializeField] private Slider _terrainBasemapDistance;
    [SerializeField] private Toggle _terrainCastShadows;

    private void Awake()
    {
        _renderScale.SetValueWithoutNotify(0.9f);
        _shadowDistance.SetValueWithoutNotify(50f);
        _terrainPixelError.SetValueWithoutNotify(5f);

        _hdr.SetIsOnWithoutNotify(true);
        _postProcessing.SetIsOnWithoutNotify(true);
        _bloom.SetIsOnWithoutNotify(true);
        _shadows.SetIsOnWithoutNotify(true);
        _softShadows.SetIsOnWithoutNotify(true);
        _roverLight.SetIsOnWithoutNotify(true);
        _rover.SetIsOnWithoutNotify(true);
        _baseStation.SetIsOnWithoutNotify(true);
        _resources.SetIsOnWithoutNotify(true);
        _terrain.SetIsOnWithoutNotify(true);
        _limitFPS.SetIsOnWithoutNotify(false);
    }

    private void OnEnable() => Bind(true);

    private void OnDisable() => Bind(false);

    private void Bind(bool subscribe)
    {

        Bind(_standardTerrainMaterial, _panel.SetStandardTerrainMaterial, subscribe);

        Bind(_terrainBasemapDistance, _panel.SetTerrainBasemapDistance, subscribe);

        Bind(_terrainCastShadows, _panel.SetTerrainCastShadows, subscribe);

        Bind(_renderScale, _panel.SetRenderScale, subscribe);
        Bind(_hdr, _panel.SetHDR, subscribe);
        Bind(_postProcessing, _panel.SetPostProcessing, subscribe);
        Bind(_bloom, _panel.SetBloom, subscribe);

        Bind(_shadows, _panel.SetShadows, subscribe);
        Bind(_softShadows, _panel.SetSoftShadows, subscribe);
        Bind(_shadowDistance, _panel.SetShadowDistance, subscribe);

        Bind(_roverLight, _panel.SetRoverLight, subscribe);

        Bind(_rover, _panel.SetRoverVisible, subscribe);
        Bind(_baseStation, _panel.SetBaseVisible, subscribe);
        Bind(_resources, _panel.SetResourcesVisible, subscribe);
        Bind(_terrain, _panel.SetTerrainVisible, subscribe);
        Bind(_terrainPixelError, _panel.SetTerrainPixelError, subscribe);

        Bind(_limitFPS, _panel.SetLimitFPS, subscribe);
    }

    private void Bind(Slider slider, UnityAction<float> action, bool subscribe)
    {
        if (subscribe)
            slider.onValueChanged.AddListener(action);
        else
            slider.onValueChanged.RemoveListener(action);
    }

    private void Bind(Toggle toggle, UnityAction<bool> action, bool subscribe)
    {
        if (subscribe)
            toggle.onValueChanged.AddListener(action);
        else
            toggle.onValueChanged.RemoveListener(action);
    }
}