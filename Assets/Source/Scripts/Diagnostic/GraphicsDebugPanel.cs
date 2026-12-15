using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class GraphicsDebugPanel : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private Camera _camera;
    [SerializeField] private Light _sun;
    [SerializeField] private Light _roverLight;
    [SerializeField] private Terrain _terrain;
    [SerializeField] private Transform _rover;
    [SerializeField] private Transform _baseStation;
    [SerializeField] private Volume[] _volumes;

    [Header("UI")]
    [SerializeField] private TMP_Text _debugText;

    [Header("Terrain Debug")]
    [SerializeField] private Material _standardTerrainMaterial;

    private Material _originalTerrainMaterial;

    private UniversalRenderPipelineAsset _pipeline;
    private RenderPipelineAsset _originalPipeline;
    private UniversalAdditionalCameraData _cameraData;

    private MeshRenderer[] _roverRenderers;
    private MeshRenderer[] _baseRenderers;

    private float _debugTimer;
    private int _originalFrameRate;

    private void Awake()
    {
        _originalTerrainMaterial = _terrain.materialTemplate;

        _originalPipeline = QualitySettings.renderPipeline;
        _originalFrameRate = Application.targetFrameRate;

        _pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        QualitySettings.renderPipeline = _pipeline;

        _cameraData = _camera.GetUniversalAdditionalCameraData();

        _roverRenderers = _rover
            .GetComponentsInChildren<MeshRenderer>(true);

        _baseRenderers = _baseStation
            .GetComponentsInChildren<MeshRenderer>(true);

        UpdateDebugText();
    }

    private void Update()
    {
        _debugTimer += Time.unscaledDeltaTime;

        if (_debugTimer < 0.5f)
            return;

        _debugTimer = 0f;

        UpdateDebugText();
    }

    public void SetRenderScale(float value)
    {
        _pipeline.renderScale = Mathf.Clamp(value, 0.5f, 1f);
    }

    public void SetHDR(bool value)
    {
        _camera.allowHDR = value;
    }

    public void SetPostProcessing(bool value)
    {
        _cameraData.renderPostProcessing = value;
    }

    public void SetBloom(bool value)
    {
        foreach (Volume volume in _volumes)
        {
            if (volume == null)
                continue;

            if (volume.profile.TryGet(out Bloom bloom))
                bloom.active = value;
        }
    }

    public void SetShadows(bool value)
    {
        _cameraData.renderShadows = value;
    }

    public void SetSoftShadows(bool value)
    {
        _sun.shadows = value ? LightShadows.Soft : LightShadows.Hard;
    }

    public void SetShadowDistance(float value)
    {
        _pipeline.shadowDistance = value;
    }

    public void SetRoverLight(bool value)
    {
        _roverLight.enabled = value;
    }

    public void SetRoverVisible(bool value)
    {
        SetRenderersVisible(_roverRenderers, value);
    }

    public void SetBaseVisible(bool value)
    {
        SetRenderersVisible(_baseRenderers, value);
    }

    public void SetTerrainVisible(bool value)
    {
        _terrain.drawHeightmap = value;
    }

    public void SetTerrainPixelError(float value)
    {
        _terrain.heightmapPixelError = value;
    }

    public void SetResourcesVisible(bool value)
    {
        Resource[] resources = FindObjectsOfType<Resource>(true);
        Deposit[] deposits = FindObjectsOfType<Deposit>(true);

        foreach (Resource resource in resources)
        {
            SetRenderersVisible(
                resource.GetComponentsInChildren<MeshRenderer>(true),
                value);
        }

        foreach (Deposit deposit in deposits)
        {
            SetRenderersVisible(
                deposit.GetComponentsInChildren<MeshRenderer>(true),
                value);
        }
    }

    private void SetRenderersVisible(
        MeshRenderer[] renderers, bool value)
    {
        foreach (MeshRenderer renderer in renderers)
        {
            if (renderer != null)
                renderer.forceRenderingOff = !value;
        }
    }

    public void SetLimitFPS(bool value)
    {
        Application.targetFrameRate = value ? 30 : _originalFrameRate;
    }

    private void UpdateDebugText()
    {
        if (_debugText == null)
            return;

        float scale = _pipeline.renderScale;

        int width = Mathf.RoundToInt(_camera.pixelWidth * scale);
        int height = Mathf.RoundToInt(_camera.pixelHeight * scale);

        string quality = QualitySettings.names[
            QualitySettings.GetQualityLevel()];

        _debugText.text =
            $"Quality: {quality}\n" +
            $"Screen: {Screen.width} x {Screen.height}\n" +
            $"Render: ~{width} x {height}\n" +
            $"Scale: {scale:F2}\n" +
            $"Shadow distance: {_pipeline.shadowDistance:F0}\n" +
            $"GPU: {SystemInfo.graphicsDeviceName}";
    }

    public void SetStandardTerrainMaterial(bool value)
    {
        _terrain.materialTemplate = value ? _standardTerrainMaterial : _originalTerrainMaterial;
    }

    public void SetTerrainBasemapDistance(float value)
    {
        _terrain.basemapDistance = value;
    }

    public void SetTerrainCastShadows(bool value)
    {
        _terrain.shadowCastingMode = value ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off;
    }
}