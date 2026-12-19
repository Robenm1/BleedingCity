
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class DetectiveFirstPersonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerCamera;

    [Header("Walking")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 14f;
    [SerializeField] private float gravity = -20f;

    [Header("Mouse Look")]
    [SerializeField, Range(0.001f, 0.2f)]
    private float mouseSensitivity = 0.025f;

    [SerializeField] private float mouseSmoothing = 0.025f;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Head Bob")]
    [SerializeField] private bool enableHeadBob = true;
    [SerializeField] private float bobFrequency = 1.7f;
    [SerializeField] private float bobAmplitude = 0.025f;
    [SerializeField] private float bobSmoothSpeed = 8f;

    [Header("Flashlight")]
    [SerializeField] private Light flashlight;
    [SerializeField] private bool flashlightStartsOn = false;

    [Header("Flashlight Audio (Optional)")]
    [SerializeField] private AudioSource flashlightAudioSource;
    [SerializeField] private AudioClip flashlightToggleSound;

    private CharacterController controller;

    private Vector3 horizontalVelocity;
    private Vector3 cameraInitialPosition;

    private Vector2 smoothedMouseDelta;
    private float verticalVelocity;
    private float cameraPitch;
    private float bobTimer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
        {
            Camera childCamera = GetComponentInChildren<Camera>();

            if (childCamera != null)
                playerCamera = childCamera.transform;
        }

        if (playerCamera != null)
        {
            cameraInitialPosition = playerCamera.localPosition;

            cameraPitch = playerCamera.localEulerAngles.x;

            if (cameraPitch > 180f)
                cameraPitch -= 360f;
        }

        // Initialize flashlight state.
        if (flashlight != null)
        {
            flashlight.enabled = flashlightStartsOn;
        }
        else
        {
            Debug.LogWarning(
                "DetectiveFirstPersonController: " +
                "No flashlight assigned.",
                this
            );
        }
    }

    private void Start()
    {
        LockCursor();
    }

    private void Update()
    {
        // Returns true if the cursor was just relocked.
        bool cursorJustLocked = HandleCursor();

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            smoothedMouseDelta = Vector2.zero;
            return;
        }

        HandleMouseLook();
        HandleMovement();
        HandleHeadBob();

        // Avoid toggling the flashlight with the same
        // click that was used to relock the cursor.
        if (!cursorJustLocked)
            HandleFlashlight();
    }

    private void HandleMouseLook()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        Vector2 rawDelta = Mouse.current.delta.ReadValue();

        float smoothing = 1f - Mathf.Exp(
            -Time.unscaledDeltaTime /
            Mathf.Max(0.001f, mouseSmoothing)
        );

        smoothedMouseDelta = Vector2.Lerp(
            smoothedMouseDelta,
            rawDelta,
            smoothing
        );

        float mouseX =
            smoothedMouseDelta.x * mouseSensitivity;

        float mouseY =
            smoothedMouseDelta.y * mouseSensitivity;

        transform.Rotate(Vector3.up, mouseX);

        cameraPitch -= mouseY;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -maxLookAngle,
            maxLookAngle
        );

        playerCamera.localRotation =
            Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                input.y += 1f;

            if (Keyboard.current.sKey.isPressed)
                input.y -= 1f;

            if (Keyboard.current.aKey.isPressed)
                input.x -= 1f;

            if (Keyboard.current.dKey.isPressed)
                input.x += 1f;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 desiredDirection =
            transform.right * input.x +
            transform.forward * input.y;

        Vector3 desiredVelocity =
            desiredDirection * walkSpeed;

        float speedChange = input.sqrMagnitude > 0.01f
            ? acceleration
            : deceleration;

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            desiredVelocity,
            speedChange * Time.deltaTime
        );

        if (controller.isGrounded &&
            verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalVelocity =
            horizontalVelocity +
            Vector3.up * verticalVelocity;

        controller.Move(
            finalVelocity * Time.deltaTime
        );
    }

    private void HandleHeadBob()
    {
        if (playerCamera == null)
            return;

        Vector3 targetPosition =
            cameraInitialPosition;

        Vector3 actualHorizontalVelocity =
            controller.velocity;

        actualHorizontalVelocity.y = 0f;

        float speed =
            actualHorizontalVelocity.magnitude;

        if (enableHeadBob &&
            controller.isGrounded &&
            speed > 0.15f)
        {
            bobTimer +=
                Time.deltaTime *
                bobFrequency *
                (speed / Mathf.Max(0.01f, walkSpeed)) *
                Mathf.PI * 2f;

            targetPosition.y +=
                Mathf.Sin(bobTimer) *
                bobAmplitude;

            targetPosition.x +=
                Mathf.Cos(bobTimer * 0.5f) *
                bobAmplitude * 0.5f;
        }
        else
        {
            bobTimer = 0f;
        }

        playerCamera.localPosition = Vector3.Lerp(
            playerCamera.localPosition,
            targetPosition,
            1f - Mathf.Exp(
                -bobSmoothSpeed * Time.deltaTime
            )
        );
    }

    private void HandleFlashlight()
    {
        if (flashlight == null ||
            Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            ToggleFlashlight();
        }
    }

    private void ToggleFlashlight()
    {
        flashlight.enabled = !flashlight.enabled;

        if (flashlightAudioSource != null &&
            flashlightToggleSound != null)
        {
            flashlightAudioSource.PlayOneShot(
                flashlightToggleSound
            );
        }
    }

    private bool HandleCursor()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnlockCursor();
            return false;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
            return true;
        }

        return false;
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        smoothedMouseDelta = Vector2.zero;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        smoothedMouseDelta = Vector2.zero;
    }

    private void OnDisable()
    {
        UnlockCursor();
    }
}
