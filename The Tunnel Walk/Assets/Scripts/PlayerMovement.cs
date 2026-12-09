using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float speedBoost = 1.5f;
    public float gravity = -9.81f;

    [Header("Look")]
    public Transform cameraTransform;
    public float mouseSensitivity = 0.1f;
    public float maxLookAngle = 80f;

    [Header("Footsteps Audio")]
    [SerializeField] private AudioClip footstepsClip;
    [SerializeField, Range(0f, 1f)] private float footstepsVolume = 1f;
    [SerializeField] private float walkPitch = 1f;
    [SerializeField] private float sprintPitch = 1.5f;

    private CharacterController controller;
    private AudioSource footstepsAudioSource;
    private float verticalRotation = 0f;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        SetupFootstepsAudio();
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
    }

    void HandleMouseLook()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseDelta.x);

        verticalRotation -= mouseDelta.y;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    void HandleMovement()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector2 input = Vector2.zero;
        float currentSpeed = walkSpeed;
        bool isSprinting = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
            input.Normalize();

            // Apply speed boost while Space is held
            if (Keyboard.current.spaceKey.isPressed)
            {
                isSprinting = true;
                currentSpeed *= speedBoost;
            }
        }

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        controller.Move(move * currentSpeed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        bool isMoving = input.sqrMagnitude > 0.01f;
        UpdateFootstepsAudio(isMoving, isSprinting);
    }

    void SetupFootstepsAudio()
    {
        if (footstepsClip == null)
        {
            footstepsClip = Resources.Load<AudioClip>("footsteps");
        }

#if UNITY_EDITOR
        if (footstepsClip == null)
        {
            footstepsClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/footsteps.mp3");
        }
#endif

        footstepsAudioSource = GetComponent<AudioSource>();
        if (footstepsAudioSource == null)
        {
            footstepsAudioSource = gameObject.AddComponent<AudioSource>();
        }

        footstepsAudioSource.playOnAwake = false;
        footstepsAudioSource.loop = true;
        footstepsAudioSource.spatialBlend = 0f;
        footstepsAudioSource.clip = footstepsClip;
    }

    void UpdateFootstepsAudio(bool isMoving, bool isSprinting)
    {
        if (footstepsAudioSource == null || footstepsClip == null)
            return;

        if (footstepsAudioSource.clip != footstepsClip)
        {
            footstepsAudioSource.clip = footstepsClip;
        }

        footstepsAudioSource.volume = Mathf.Clamp01(footstepsVolume) * MainMenu.SoundVolume;
        footstepsAudioSource.pitch = isSprinting ? sprintPitch : walkPitch;

        if (isMoving)
        {
            if (!footstepsAudioSource.isPlaying)
            {
                footstepsAudioSource.Play();
            }
        }
        else if (footstepsAudioSource.isPlaying)
        {
            footstepsAudioSource.Stop();
        }
    }

    void OnDisable()
    {
        if (footstepsAudioSource != null && footstepsAudioSource.isPlaying)
        {
            footstepsAudioSource.Stop();
        }
    }
}