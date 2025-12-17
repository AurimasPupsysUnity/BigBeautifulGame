using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CottonEyeJoe : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5.0f;
    [SerializeField] private float sprintSpeed = 8.0f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Look Settings")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float mouseSensitivity = 2.0f;
    [SerializeField] private float upLookLimit = -80.0f;
    [SerializeField] private float downLookLimit = 80.0f;

    [Header("Crouch Settings")]
    [SerializeField] private float crouchHeight = 1.0f;
    [SerializeField] private float standingHeight = 2.0f;
    [SerializeField] private float crouchTransitionSpeed = 10f;

    // Internal State
    private CharacterController controller;
    private Vector3 velocity;
    private Vector2 currentInput;
    private float xRotation = 0f;
    private bool isSprinting;
    private bool isCrouching;
    private bool isGrounded;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        // Lock cursor for FPS gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleGroundedState();
        HandleMovementInput();
        HandleMouseLook();
        HandleCrouch();
        HandleJump();
        ApplyGravity();
    }

    private virtual void HandleGroundedState()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            // Small offset to keep the player pinned to the floor
            velocity.y = -2f;
        }
    }

    private void HandleMovementInput()
    {
        // Get Input
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        isSprinting = Input.GetKey(KeyCode.LeftShift) && !isCrouching;

        // Determine Speed
        float currentSpeed = isCrouching ? crouchSpeed : (isSprinting ? sprintSpeed : walkSpeed);
        
        // Calculate direction relative to transform
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        
        // Move the controller
        controller.Move(move * currentSpeed * Time.deltaTime);
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotate Camera Up/Down
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, upLookLimit, downLookLimit);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate Body Left/Right
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded && !isCrouching)
        {
            // Use the formula: v = sqrt(h * -2 * g)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            isCrouching = !isCrouching;
        }

        float targetHeight = isCrouching ?? crouchHeight : standingHeight;
        float newHeight = Mathf.Lerp(controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
        controller.height = newHeight;
    }

    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}