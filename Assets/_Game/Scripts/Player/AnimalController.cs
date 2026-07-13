using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Impounded
{
    /// <summary>
    /// Third-person movement for both animals. One script, per-animal tuning:
    /// the cat gets a higher jump and a bit more speed via inspector values.
    /// Reads Move/Jump from the PlayerInput on the same GameObject.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInput))]
    public class AnimalController : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private AnimalKind kind = AnimalKind.Dog;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float acceleration = 30f;
        [SerializeField] private float rotationSpeed = 720f;

        [Header("Jumping")]
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -25f;
        [Tooltip("Grace period after walking off a ledge during which a jump still works.")]
        [SerializeField] private float coyoteTime = 0.12f;
        [Tooltip("How early before landing a jump press is remembered.")]
        [SerializeField] private float jumpBufferTime = 0.12f;

        public AnimalKind Kind => kind;
        public bool IsGrounded { get; private set; }
        public float CurrentSpeed => new Vector2(horizontalVelocity.x, horizontalVelocity.z).magnitude;
        public float NormalizedSpeed => moveSpeed > 0.01f ? CurrentSpeed / moveSpeed : 0f;
        public float VerticalVelocity => verticalVelocity;

        /// <summary>Fired the moment a jump actually launches (for animation/SFX).</summary>
        public event Action Jumped;

        private CharacterController characterController;
        private PlayerInput playerInput;
        private InputAction moveAction;
        private InputAction jumpAction;

        private Transform cameraTransform;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;
        private float lastGroundedTime = float.NegativeInfinity;
        private float lastJumpPressedTime = float.NegativeInfinity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            playerInput = GetComponent<PlayerInput>();
        }

        private void OnEnable()
        {
            if (playerInput.actions == null)
            {
                Debug.LogError($"{name}: PlayerInput has no Input Actions asset assigned. " +
                               "Assign Assets/_Game/Input/AnimalControls.inputactions.", this);
                enabled = false;
                return;
            }

            moveAction = playerInput.actions["Move"];
            jumpAction = playerInput.actions["Jump"];
        }

        /// <summary>Called by CoopBootstrap so movement is relative to this player's camera.</summary>
        public void SetCamera(Transform cam) => cameraTransform = cam;

        /// <summary>Safely teleport a CharacterController (it ignores transform writes while enabled).</summary>
        public void TeleportTo(Vector3 position, Quaternion rotation)
        {
            characterController.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            characterController.enabled = true;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            // --- Read input, camera-relative ---
            Vector2 input = moveAction.ReadValue<Vector2>();
            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 forward = Vector3.forward;
            Vector3 right = Vector3.right;
            if (cameraTransform != null)
            {
                forward = cameraTransform.forward;
                forward.y = 0f;
                forward.Normalize();
                right = cameraTransform.right;
                right.y = 0f;
                right.Normalize();
            }

            Vector3 desiredVelocity = (forward * input.y + right * input.x) * moveSpeed;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desiredVelocity, acceleration * dt);

            // --- Jumping with coyote time + input buffering ---
            if (jumpAction.WasPressedThisFrame())
                lastJumpPressedTime = Time.time;

            IsGrounded = characterController.isGrounded;
            if (IsGrounded)
            {
                lastGroundedTime = Time.time;
                if (verticalVelocity < -2f)
                    verticalVelocity = -2f; // small stick-to-ground force
            }

            bool jumpBuffered = Time.time - lastJumpPressedTime <= jumpBufferTime;
            bool canCoyoteJump = Time.time - lastGroundedTime <= coyoteTime;
            if (jumpBuffered && canCoyoteJump)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                lastJumpPressedTime = float.NegativeInfinity;
                lastGroundedTime = float.NegativeInfinity;
                IsGrounded = false;
                Jumped?.Invoke();
            }

            verticalVelocity += gravity * dt;

            // --- Move & face travel direction ---
            characterController.Move((horizontalVelocity + Vector3.up * verticalVelocity) * dt);

            if (horizontalVelocity.sqrMagnitude > 0.04f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(horizontalVelocity.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * dt);
            }
        }
    }
}
