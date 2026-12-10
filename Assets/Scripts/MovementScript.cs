
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Jump Settings")]
    public float coyoteTime = 0.15f;
    public float jumpBufferTime = 0.12f;

    [Header("Visual")]
    public Transform playerVisual;

    private Rigidbody rigidBody;
    private CapsuleCollider capsule;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private Quaternion originalVisualRotation;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip squeakSound;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        if (playerVisual != null)
            originalVisualRotation = playerVisual.localRotation;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (audioSource != null && squeakSound != null && !audioSource.isPlaying)
                audioSource.PlayOneShot(squeakSound);
            }
    }

    void FixedUpdate()
    {
        if (Keyboard.current == null)
            return;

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

        if (horizontal != 0f && playerVisual != null)
        {
            if (horizontal < 0f)
                playerVisual.localRotation = originalVisualRotation * Quaternion.Euler(0f, 180f, 0f);
            else
                playerVisual.localRotation = originalVisualRotation;
        }

        if (IsGrounded())
            coyoteTimeCounter = coyoteTime;
        else
            coyoteTimeCounter -= Time.fixedDeltaTime;

        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            rigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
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
