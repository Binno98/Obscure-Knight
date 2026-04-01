using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UserInput : MonoBehaviour
{
    public static UserInput instance;

    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool DashInput { get; private set; }
    public bool AttackInput { get; private set; }
    public bool IsJumping { get; private set; }

    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _attackAction;
    private InputAction _dashAction;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        _playerInput = GetComponent<PlayerInput>();

        SetupInputActions();
    }

    private void Update()
    {
        UpdateInputs();
    }

    private void SetupInputActions()
    {
     _moveAction=_playerInput.actions["Move"];
     _jumpAction = _playerInput.actions["Jump"];
     _attackAction = _playerInput.actions["Attack"];
     _dashAction = _playerInput.actions["Dash"];
    }

    private void UpdateInputs()
    {
        MoveInput = _moveAction.ReadValue<Vector2>();
        JumpPressed = _jumpAction.WasPerformedThisFrame();
        AttackInput = _attackAction.WasPerformedThisFrame();
        DashInput = _dashAction.WasPerformedThisFrame();

        if (_jumpAction.ReadValue<float>() > 0.1f) 
        {
            IsJumping = true;
        }
        else
        {
            IsJumping = false;
        }
    }
}
