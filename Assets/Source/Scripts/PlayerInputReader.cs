using System;
using UnityEngine;
using Zenject;

public class PlayerInputReader : IInitializable, IDisposable
{
    [Inject] private VirtualStickInput _virtualStick;

    public Vector2 Move => GetMove();
    public bool IsPausePressed => _controls.System.Pause.WasPressedThisFrame();

    private bool _isMoveEnabled;

    private Controls _controls;

    public PlayerInputReader(VirtualStickInput virtualStick)
    {
        _virtualStick = virtualStick;
        _controls = new Controls();
    }

    public void Initialize()
    {
        _controls.System.Enable();
    }

    public void Dispose()
    {
        _controls.Player.Disable();
        _controls.System.Disable();

        _isMoveEnabled = false;

        _controls.Dispose();

    }

    public Vector2 GetMove()
    {
        if(_isMoveEnabled == false)
            return Vector2.zero;

        if (_virtualStick != null)
        {
            if (_virtualStick.IsActive)
                return _virtualStick.Value;
        }

        return _controls.Player.Move.ReadValue<Vector2>();
    }

    public void EnableGameplayInput()
    {
        _controls.Player.Enable();
        _isMoveEnabled = true;
    }

    public void DisableGameplayInput()
    {
        _controls.Player.Disable();
        _isMoveEnabled = false;
    }
}