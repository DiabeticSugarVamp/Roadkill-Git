using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpPower = 8f;
    public float gravity = 20f;

    [Header("Camera Settings")]
    public Transform playerCamera;
    public float mouseSensitivity = 2f;
    public float lookXLimit = 75f;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float staminaDrainRate = 20f;   // per second
    public float staminaRecoverRate = 15f; // per second

    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0f;
    private float currentStamina;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentStamina = maxStamina;
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
        RegenerateStamina();
    }

    void HandleMovement()
    {
        if (controller.isGrounded)
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            bool isTryingToRun = Input.GetKey(KeyCode.LeftShift) && (moveX != 0 || moveZ != 0);
            bool canRun = currentStamina > 0f;

            bool isRunning = isTryingToRun && canRun;
            float speed = isRunning ? runSpeed : walkSpeed;

            Vector3 move = transform.TransformDirection(new Vector3(moveX, 0, moveZ));
            moveDirection = move * speed;

            if (Input.GetButtonDown("Jump"))
            {
                moveDirection.y = jumpPower;
            }

            // Handle stamina drain
            if (isRunning)
                currentStamina -= staminaDrainRate * Time.deltaTime;
        }

        // Apply gravity
        moveDirection.y -= gravity * Time.deltaTime;

        // Move player
        controller.Move(moveDirection * Time.deltaTime);

        // Clamp stamina
        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
    }

    void RegenerateStamina()
    {
        // Regenerate stamina only when not running
        if (!Input.GetKey(KeyCode.LeftShift) || moveDirection.magnitude == 0)
        {
            currentStamina += staminaRecoverRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
        }
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        playerCamera.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.Rotate(Vector3.up * mouseX);
    }

    // Optional: public method for UI
    public float GetStaminaPercentage()
    {
        return currentStamina / maxStamina;
    }
}
