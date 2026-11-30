using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class InputReader : MonoBehaviour
{
    private InputMap input;

    // Movement Value
    public Vector2 MoveValue { get; private set; }
    public bool RunValue { get; private set; }
    public bool CrouchValue { get; private set; } = false;

    // Action
    public event Action FlashLightEvent;
    public event Action InteractEvent;

    public event Action PauseEvent;


    private void Awake()
    {
        if (input == null)
        {
            input = new InputMap();
        }
    }

    private void OnEnable()
    {
        input.Enable();

        input.Gameplay.Move.performed += OnMove;
        input.Gameplay.Move.canceled += OnMove;

        input.Gameplay.Run.performed += OnRun;
        input.Gameplay.Run.canceled += OnRun;

        input.Gameplay.Crouch.performed += OnCrouch;
        input.Gameplay.Crouch.canceled += OnCrouch;

        input.Gameplay.FlashLight.performed += OnFlashLight;

        input.Gameplay.Interact.performed += OnInteract;

        input.Gameplay.Pause.performed += OnPause;
    }

    private void OnDisable()
    {
        input.Gameplay.Move.performed -= OnMove;
        input.Gameplay.Move.canceled -= OnMove;

        input.Gameplay.Run.performed -= OnRun;
        input.Gameplay.Run.canceled -= OnRun;

        input.Gameplay.Crouch.performed -= OnCrouch;
        input.Gameplay.Crouch.canceled -= OnCrouch;

        input.Gameplay.FlashLight.performed -= OnFlashLight;

        input.Gameplay.Interact.performed -= OnInteract;

        input.Gameplay.Pause.performed -= OnPause;

        input.Disable();
    }

    #region Movement

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveValue = context.ReadValue<Vector2>();
    }

    private void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            RunValue = true;
        }
        else
        {
            RunValue = false;
        }
    }

    private void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            CrouchValue = true;
        }
        else
        {
            CrouchValue = false;
        }
    }

    #endregion

    #region Action

    private void OnFlashLight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            FlashLightEvent?.Invoke();
        }
    }
    private void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            InteractEvent?.Invoke();
        }
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            PauseEvent?.Invoke();
        }
    }

    #endregion
}
