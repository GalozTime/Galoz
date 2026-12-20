
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;

    [Header("Player Actions")]
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }

    public bool Sprint { get; private set; }

    public bool JumpPressed { get; private set; }

    private void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.action.performed += OnMove;
            moveAction.action.canceled += OnMove;
            moveAction.action.Enable();
        }

        if (lookAction != null)
        {
            lookAction.action.performed += OnLook;
            lookAction.action.canceled += OnLook;
            lookAction.action.Enable();
        }

        if (jumpAction != null)
        {
            jumpAction.action.performed += OnJump;
            jumpAction.action.Enable();
        }

        if (sprintAction != null)
        {
            sprintAction.action.performed += OnSprint;
            sprintAction.action.canceled += OnSprint;
            sprintAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.action.performed -= OnMove;
            moveAction.action.canceled -= OnMove;
            moveAction.action.Disable();
        }

        if (lookAction != null)
        {
            lookAction.action.performed -= OnLook;
            lookAction.action.canceled -= OnLook;
            lookAction.action.Disable();
        }

        if (jumpAction != null)
        {
            jumpAction.action.performed -= OnJump;
            jumpAction.action.Disable();
        }

        if (sprintAction != null)
        {
            sprintAction.action.performed -= OnSprint;
            sprintAction.action.canceled -= OnSprint;
            sprintAction.action.Disable();
        }

        Move = Vector2.zero;
        Look = Vector2.zero;
        Sprint = false;
        JumpPressed = false;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        Move = ctx.ReadValue<Vector2>();
    }

    private void OnLook(InputAction.CallbackContext ctx)
    {
        Look = ctx.ReadValue<Vector2>();
    }

    private void OnJump(InputAction.CallbackContext ctx)
    {
        JumpPressed = true;
    }

    private void OnSprint(InputAction.CallbackContext ctx)
    {
        Sprint = ctx.ReadValueAsButton();
    }

    public bool ConsumeJumpPressed()
    {
        bool pressed = JumpPressed;
        JumpPressed = false;

        return pressed;
    }
}



