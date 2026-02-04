using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour {
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6.0f;
    [SerializeField] private float sprintModifier = 1.5f;
    [SerializeField] private float airControlMultiplier = 0.5f;

    [Header("Gravity & Jump")]
    [SerializeField] private float gravity = -20.0f;
    [SerializeField] private float jumpForce = 8.0f;

    [Header("Ground Check")]
    [SerializeField] private float groundedStickForce = -2.0f;

    private CharacterController characterController;
    private PlayerInput playerInput;

    private Vector2 moveInput;
    private float sprintInput = 1f;
    private Vector3 velocity;

    private bool isGrounded;

    public event Action<Vector2> OnMoveChanged;
    public event Action<float> OnSprintChanged;
    public event Action<bool> OnJumpChanged;
    public event Action<bool> OnIsGroundedChanged;

    private void Awake() {
        characterController = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable() {
        playerInput.actions["Move"].performed += this.OnMove;
        playerInput.actions["Move"].canceled += this.OnMove;
        playerInput.actions["Sprint"].performed += this.OnSprint;
        playerInput.actions["Sprint"].canceled += this.OnSprint;

        playerInput.actions["Jump"].performed += this.OnJump;
    }

    private void OnDisable() {
        playerInput.actions["Move"].performed -= this.OnMove;
        playerInput.actions["Move"].canceled -= this.OnMove;

        playerInput.actions["Jump"].performed -= this.OnJump;
    }

    private void Update() {
        this.UpdateGroundedState();
        this.ApplyMovement();
        this.ApplyGravity();
    }

    private void OnMove(InputAction.CallbackContext context) {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnJump(InputAction.CallbackContext context) {
        if (!isGrounded) {
            return;
        }

        velocity.y = Mathf.Sqrt(jumpForce * -2.0f * gravity);
    }

    private void OnSprint(InputAction.CallbackContext context) {
        sprintInput = context.performed ? sprintModifier : 1.0f;
        NotifySprintChanged(sprintInput);

    }

    private void ApplyMovement() {
        Vector3 moveDirection =
            transform.right * moveInput.x +
            transform.forward * moveInput.y;

        float control = isGrounded ? 1.0f : airControlMultiplier;

        Vector3 horizontalMove = moveDirection * moveSpeed * control * sprintInput;

        characterController.Move(
            (horizontalMove + Vector3.up * velocity.y) * Time.deltaTime
        );
    }

    private void ApplyGravity() {
        if (isGrounded && velocity.y < 0f) {
            velocity.y = groundedStickForce;
        }

        velocity.y += gravity * Time.deltaTime;
    }

    private void UpdateGroundedState() {
        isGrounded = characterController.isGrounded;
        NotifyIsGrounded();
    }

    public void AddVerticalVelocity(float force) {
        velocity.y = force;
    }

    public void AddExternalForce(Vector3 force) {
        velocity += force;
    }

    public bool IsGrounded() {
        return isGrounded;
    }

    public void NotifyIsGrounded() {
        OnIsGroundedChanged?.Invoke(isGrounded);
    }

    public void NotifySprintChanged(float sprintSpeed) {
        OnSprintChanged?.Invoke(sprintSpeed);
    }

    public void NotifyMoveChanged() {
        OnMoveChanged?.Invoke(moveInput);
    }

    public void NotifyJumpChanged() {

    }
}