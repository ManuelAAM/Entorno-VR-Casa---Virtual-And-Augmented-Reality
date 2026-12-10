using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class Script_Moves : MonoBehaviour
{
    [Header("InputSystem")]
    [SerializeField] InputActionReference moveValues;
    [SerializeField] InputActionReference mLook;
    [SerializeField] InputActionReference sprintAction;

    [Header("Camera")]
    [SerializeField] Transform playerCamera;

    [Header("Speeds")]
    [SerializeField] float speed = 2.8f;
    [SerializeField] float runSpeed = 5.4f;
    [SerializeField] float rotSpeed = 0.15f;
    [SerializeField] float gravity = -9.8f;

    [Header("AudioClips")]
    [SerializeField] AudioClip steps;
    [SerializeField] float walkPitch = 1.0f;
    [SerializeField] float runPitch = 1.38f;

    CharacterController characterController;
    AudioSource audioS;

    Vector2 moveTo;
    Vector2 mLookV;
    bool isSprinting;
    float verticalVelocity;
    float cameraRot = 0f;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        audioS = GetComponent<AudioSource>();
        audioS.loop = true;
        audioS.playOnAwake = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        if (moveValues != null)
        {
            moveValues.action.Enable();
            moveValues.action.performed += MoveAction;
            moveValues.action.canceled += StopPlayer;
        }
        if (mLook != null)
        {
            mLook.action.Enable();
            mLook.action.performed += MouseMotion;
            mLook.action.canceled += MouseStop;
        }
        if (sprintAction != null)
        {
            sprintAction.action.Enable();
            sprintAction.action.performed += StartSprint;
            sprintAction.action.canceled += StopSprint;
        }
    }

    private void OnDisable()
    {
        if (moveValues != null)
        {
            moveValues.action.performed -= MoveAction;
            moveValues.action.canceled -= StopPlayer;
            moveValues.action.Disable();
        }
        if (mLook != null)
        {
            mLook.action.performed -= MouseMotion;
            mLook.action.canceled -= MouseStop;
            mLook.action.Disable();
        }
        if (sprintAction != null)
        {
            sprintAction.action.performed -= StartSprint;
            sprintAction.action.canceled -= StopSprint;
            sprintAction.action.Disable();
        }
    }

    private void MouseMotion(InputAction.CallbackContext obj)
    {
        mLookV = obj.ReadValue<Vector2>();
    }

    private void MouseStop(InputAction.CallbackContext obj)
    {
        mLookV = Vector2.zero;
    }

    private void MoveAction(InputAction.CallbackContext obj)
    {
        moveTo = obj.ReadValue<Vector2>();
    }

    private void StopPlayer(InputAction.CallbackContext obj)
    {
        moveTo = Vector2.zero;
        if (audioS != null && audioS.isPlaying && audioS.clip == steps)
        {
            audioS.Stop();
        }
    }

    private void StartSprint(InputAction.CallbackContext obj)
    {
        isSprinting = true;
    }

    private void StopSprint(InputAction.CallbackContext obj)
    {
        isSprinting = false;
    }

    void RotatePlayer()
    {
        if (playerCamera == null) return;

        // Read mouse delta directly each frame so camera never drifts
        Vector2 lookDelta = Vector2.zero;
        if (mLook != null && mLook.action != null)
            lookDelta = mLook.action.ReadValue<Vector2>();
        else if (Mouse.current != null)
            lookDelta = Mouse.current.delta.ReadValue();

        float mouseX = lookDelta.x * rotSpeed;
        float mouseY = lookDelta.y * rotSpeed;

        transform.Rotate(Vector3.up * mouseX);

        cameraRot -= mouseY;
        cameraRot = Mathf.Clamp(cameraRot, -75f, 75f);
        playerCamera.localRotation = Quaternion.Euler(cameraRot, 0f, 0f);
    }

    void Update()
    {
        // Allow unlocking cursor with Escape and re-locking on left click
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Cursor.lockState != CursorLockMode.Locked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            RotatePlayer();
        }

        // Read movement from InputActionReference if wired, otherwise fallback to Keyboard.current
        Vector2 inputMove = Vector2.zero;
        if (moveValues != null && moveValues.action != null)
        {
            inputMove = moveValues.action.ReadValue<Vector2>();
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) inputMove.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) inputMove.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) inputMove.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) inputMove.x -= 1f;
        }
        moveTo = inputMove;

        if (sprintAction != null && sprintAction.action != null)
            isSprinting = sprintAction.action.IsPressed();
        else if (Keyboard.current != null)
            isSprinting = Keyboard.current.leftShiftKey.isPressed;

        Vector3 direction = transform.right * moveTo.x + transform.forward * moveTo.y;
        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        float currentSpeed = isSprinting ? runSpeed : speed;
        Vector3 finalMove = direction * currentSpeed + Vector3.up * verticalVelocity;
        characterController.Move(finalMove * Time.deltaTime);

        // Footsteps audio while moving on the ground
        bool isMoving = moveTo.sqrMagnitude > 0.01f && characterController.isGrounded;
        if (isMoving && steps != null)
        {
            audioS.pitch = isSprinting ? runPitch : walkPitch;
            if (!audioS.isPlaying || audioS.clip != steps)
            {
                audioS.clip = steps;
                audioS.Play();
            }
        }
        else if (audioS.isPlaying && audioS.clip == steps)
        {
            audioS.Stop();
        }
    }
}
