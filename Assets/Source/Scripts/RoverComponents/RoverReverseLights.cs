using UnityEngine;
using Zenject;

[RequireComponent(typeof(MeshRenderer))]
public class RoverReverseLights : MonoBehaviour
{
    [Inject] private PlayerInputReader _inputReader;

    [SerializeField] private Material _normalMaterial;
    [SerializeField] private Material _reverseMaterial;
    [SerializeField] private int _lightsMatIndex = 1;

    private Material[] _materials;
    private MeshRenderer _meshRenderer;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _materials = _meshRenderer.sharedMaterials;
    }

    private void Update()
    {
        Material targetMaterial = _inputReader.IsReverseHeld ? _reverseMaterial : _normalMaterial;

        if (_materials[_lightsMatIndex] == targetMaterial)
            return;

        _materials[_lightsMatIndex] = targetMaterial;
        _meshRenderer.sharedMaterials = _materials;
    }
}