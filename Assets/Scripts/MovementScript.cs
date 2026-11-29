
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    private Rigidbody rigidBody;
    private CapsuleCollider capsule;
    private bool jumpPressed;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }
    }

    void FixedUpdate()
    {
        float horizontal = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            horizontal = 1f;

        rigidBody.linearVelocity = new Vector3(
            horizontal * moveSpeed,
            rigidBody.linearVelocity.y,
            0f
        );

        if (jumpPressed)
        {
            if (IsGrounded())
            {
                rigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }

            jumpPressed = false;
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(
            capsule.bounds.center,
            Vector3.down,
            capsule.bounds.extents.y + 0.15f
        );
    }
}
