using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 4f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private PlayerInputReader input;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();


    }

    void Update()
    {
        Vector3 direction = GetMoveDirection();
        RotateCharacter(direction);
        MoveCharacter(direction);

        
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.Move.y + right * input.Move.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void RotateCharacter(Vector3 direction)
    {
        if(direction.sqrMagnitude < 0.001f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            1 - Mathf.Exp(-rotationSpeed * Time.deltaTime)
        );
    }

    private void MoveCharacter(Vector3 direction)
    {
        if(input.Move.sqrMagnitude < 0.001f)
        {
            animator.SetBool("isWalking", false);
        }
        else
        {
            animator.SetBool("isWalking", true);
        }
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;
        CollisionFlags flags = 
            controller.Move(velocity * Time.deltaTime);
        if((flags & CollisionFlags.Below) != 0)
            verticalVelocity = 0f;
    }
}
