using UnityEngine;

public class MouseLook : MonoBehaviour {
    [Header("References")]
    [SerializeField] private Transform playerBody;

    [Header("Settings")]
    [SerializeField] private float mouseSensitivity = 2.0f;
    [SerializeField] private float smoothTime = 0.05f;
    [SerializeField] private float maxLookAngle = 80.0f;

    private float targetYaw;
    private float targetPitch;

    private float currentYaw;
    private float currentPitch;

    private float yawVelocity;
    private float pitchVelocity;

    private void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate() {
        this.UpdateMouseInput();
        this.ApplyRotation();
    }

    private void UpdateMouseInput() {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        targetYaw += mouseX;
        targetPitch -= mouseY;

        targetPitch = Mathf.Clamp(targetPitch, -maxLookAngle, maxLookAngle);
    }

    private void ApplyRotation() {
        currentYaw = Mathf.SmoothDamp(
            currentYaw,
            targetYaw,
            ref yawVelocity,
            smoothTime
        );

        currentPitch = Mathf.SmoothDamp(
            currentPitch,
            targetPitch,
            ref pitchVelocity,
            smoothTime
        );

        // Rotate player body (yaw)
        playerBody.rotation = Quaternion.Euler(0f, currentYaw, 0f);

        // Rotate camera holder (pitch)
        transform.localRotation = Quaternion.Euler(currentPitch, 0f, 0f);
    }
}