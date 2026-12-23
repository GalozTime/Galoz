
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private PlayerInputReader input;

    private float verticalVelocity;
    private bool isGrounded;
    private bool isRunning;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();

        if (animator == null)
    animator = GetComponentInChildren<Animator>();

if (animator != null)
    animator.applyRootMotion = false;
    }

    private void Update()
    {
        Vector3 direction = GetMoveDirection();

        Sprint();

        RotateCharacter(direction);

        Jump();

        MoveCharacter(direction);

        UpdateAnimations();
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction =
            forward * input.Move.y +
            right * input.Move.x;

        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void RotateCharacter(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion target = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            1f - Mathf.Exp(-rotationSpeed * Time.deltaTime)
        );
    }

    private void Sprint()
    {
        isRunning = input.Sprint && input.Move.sqrMagnitude > 0.001f;
    }

    private void Jump()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (input.ConsumeJumpPressed() && isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    private void MoveCharacter(Vector3 direction)
    {
        float currentSpeed = isRunning ? sprintSpeed : walkSpeed;

        Vector3 velocity = direction * currentSpeed;

        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);

        isGrounded = controller.isGrounded;

        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
    }

    private void UpdateAnimations()
    {
        if (animator == null)
            return;

        bool hasMovement = input.Move.sqrMagnitude > 0.001f;

        animator.SetBool("isWalking",
            hasMovement && !isRunning && isGrounded);

        animator.SetBool("isRunning",
            isRunning && isGrounded);

        animator.SetBool("isGrounded", isGrounded);
    }
}
