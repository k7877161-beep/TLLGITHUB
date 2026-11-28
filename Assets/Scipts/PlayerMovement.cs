using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float crouchSpeedMultiplier = 0.5f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1f;

    private CharacterController characterController;
    private InputSystem_Actions input;

    private float normalHeight;
    private float currentSpeed;
    private float verticalVelocity;
    private bool isCrouching;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        normalHeight = characterController.height;
        currentSpeed = movementSpeed;

        input = new InputSystem_Actions();
    }

    private void OnEnable() { input.Player.Enable(); }
    private void OnDisable() { input.Player.Disable(); }
    private void OnDestroy() { input.Dispose(); }

    private void Update()
    {
        HandleMovement();
        HandleCrouch();
    }

    private void HandleMovement()
    {
        Vector2 moveInput = input.Player.Move.ReadValue<Vector2>();
        Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y) * currentSpeed;

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (input.Player.Jump.WasPressedThisFrame() && characterController.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        characterController.Move(move * Time.deltaTime);
    }

    private void HandleCrouch()
    {
        if (input.Player.Crouch.WasPressedThisFrame() && !isCrouching)
        {
            isCrouching = true;
            characterController.height = crouchHeight;
            currentSpeed = movementSpeed * crouchSpeedMultiplier;
        }
        else if (input.Player.Crouch.WasReleasedThisFrame() && isCrouching)
        {
            isCrouching = false;
            characterController.height = normalHeight;
            currentSpeed = movementSpeed;
        }
    }
}