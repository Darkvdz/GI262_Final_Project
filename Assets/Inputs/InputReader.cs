using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class InputReader : MonoBehaviour
{
    private InputMaps input;

    // Movement Value
    public Vector2 MoveValue { get; private set; }
    public bool CrouchValue { get; private set; } = false;

    // Action
    public event Action FlashLightEvent;

    private void Awake()
    {
        if (input == null)
        {
            input = new InputMaps();
        }
    }

    private void OnEnable()
    {
        input.Enable();

        input.Gameplay.Move.performed += OnMove;
        input.Gameplay.Move.canceled += OnMove;

        input.Gameplay.Crouch.performed += OnCrouch;
        input.Gameplay.Crouch.canceled += OnCrouch;

        input.Gameplay.FlashLight.performed += OnFlashLight;
    }

    private void OnDisable()
    {
        input.Gameplay.Move.performed -= OnMove;
        input.Gameplay.Move.canceled -= OnMove;

        input.Gameplay.Crouch.performed -= OnCrouch;
        input.Gameplay.Crouch.canceled -= OnCrouch;

        input.Gameplay.FlashLight.performed -= OnFlashLight;

        input.Disable();
    }

    #region Movement

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveValue = context.ReadValue<Vector2>();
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

    #endregion
}
