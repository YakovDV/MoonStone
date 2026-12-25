using UnityEngine;
using Zenject;

public class DireсtionToBase : MonoBehaviour
{
    [Inject] private RoverBase _roverBase;
    [SerializeField] private ResourceStorage _resourceStorage;

    [SerializeField] private CanvasGroup _arrowCanvas;

    private void OnEnable()
    {
        _resourceStorage.MassChanged += OnMassChanged;
        _arrowCanvas.alpha = 0;
    }

    private void OnDisable()
    {
        _resourceStorage.MassChanged -= OnMassChanged;
    }

    private void Update()
    {
        if (_arrowCanvas.alpha == 0)
            return;

        Vector3 direction = _roverBase.transform.position - _resourceStorage.transform.position;

        _arrowCanvas.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    private void OnMassChanged(float mass)
    {
        if (Mathf.Approximately(mass, _resourceStorage.MaxCapacity))
        {
            if (_arrowCanvas.alpha == 1)
                return;

            _arrowCanvas.alpha = 1;
        }
        else if (Mathf.Approximately(mass, 0f))
        {
            if (_arrowCanvas.alpha == 0)
                return;

            _arrowCanvas.alpha = 0;
        }
    }
}
