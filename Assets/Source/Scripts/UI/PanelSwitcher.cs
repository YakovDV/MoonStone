using UnityEngine;

public class PanelSwitcher : MonoBehaviour
{
    [SerializeField] private UIPanel[] _panels;

    private UIPanel _currentPanel;
    private UIPanel _currentModal;

    private void Awake()
    {
        CloseAll();
    }

    public void Show(ScreenID id)
    {
        UIPanel requestedPanel = GetPanel(id);

        if (requestedPanel == null)
        {
            Debug.LogError($"PanelSwitcher does not contain a UI panel with ID {id}!");
            return;
        }

        CloseModal();

        if (_currentModal == requestedPanel || _currentPanel == requestedPanel)
            return;

        if (_currentPanel != null)
            _currentPanel.Close();

        requestedPanel.Open();
        _currentPanel = requestedPanel;
    }

    public void ShowModal(ScreenID id)
    {
        UIPanel requestedPanel = GetPanel(id);

        if (requestedPanel == null)
        {
            Debug.LogError($"PanelSwitcher does not contain a UI panel with ID {id}!");
            return;
        }

        if (_currentModal == requestedPanel || _currentPanel == requestedPanel)
            return;

        if (_currentModal != null)
            _currentModal.Close();

        if (_currentPanel != null)
            _currentPanel.SetInteractable(false);

        requestedPanel.Open();
        _currentModal = requestedPanel;
    }

    public void CloseModal()
    {
        if (_currentModal == null)
            return;

        _currentModal.Close();

        if (_currentPanel != null)
            _currentPanel.SetInteractable(true);

        _currentModal = null;
    }

    public void CloseAll()
    {
        for (int i = 0; i < _panels.Length; i++)
        {
            _panels[i].Close();
        }

        _currentPanel = null;
        _currentModal = null;
    }

    private UIPanel GetPanel(ScreenID id)
    {
        for (int i = 0; i < _panels.Length; i++)
        {
            if (_panels[i].ID == id)
                return _panels[i];
        }

        return null;
    }
}
