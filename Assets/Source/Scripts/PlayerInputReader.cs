using System;
using UnityEngine;
using Zenject;

public class PlayerInputReader : IInitializable, IDisposable, ITickable
{
    private readonly VirtualInput _virtualInput;
    private readonly Controls _controls;
    private bool _isMoveEnabled;

    public Vector2 Move { get; private set; }
    public bool IsReverseHeld { get; private set; }
    public InputType CurrentInputType { get; private set; }

    public bool IsPausePressed => _controls.System.Pause.WasPressedThisFrame();

    public event Action<InputType> InputTypeChanged;

    public PlayerInputReader(VirtualInput virtualInput)
    {
        _virtualInput = virtualInput;
        _controls = new Controls();
    }

    public void Initialize()
    {
        _controls.System.Enable();

        SetInputType(InputType.Keyboard);
    }

    public void Dispose()
    {
        _controls.Player.Disable();
        _controls.System.Disable();

        _isMoveEnabled = false;

        _controls.Dispose();
    }

    public void Tick()
    {
        if (_isMoveEnabled == false)
            return;

        if (_virtualInput.IsActive || _virtualInput.IsReverseHeld)
        {
            Move = _virtualInput.Value;
            IsReverseHeld = _virtualInput.IsReverseHeld;

            SetInputType(InputType.Virtual);
            return;
        }

        Move = _controls.Player.Move.ReadValue<Vector2>();
        IsReverseHeld = _controls.Player.ReverseMove.IsPressed();

        if (Move != Vector2.zero || IsReverseHeld)
            SetInputType(InputType.Keyboard);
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

        Move = Vector2.zero;
        IsReverseHeld = false;

        _virtualInput.SetReverseHeld(false);
    }

    private void SetInputType(InputType inputType)
    {
        if (CurrentInputType == inputType)
            return;

        CurrentInputType = inputType;
        InputTypeChanged?.Invoke(inputType);
    }
}

public enum InputType
{
    Undefined = 0,
    Keyboard = 1,
    Virtual = 2,
}