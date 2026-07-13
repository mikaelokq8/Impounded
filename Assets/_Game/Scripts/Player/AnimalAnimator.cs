using UnityEngine;

namespace Impounded
{
    /// <summary>
    /// Bridges AnimalController state to whatever Animator the model has.
    /// Expected parameters (all optional — missing ones are skipped, so
    /// capsule placeholders with no Animator work fine):
    ///   Speed    (float)  0..1 normalized movement speed
    ///   Grounded (bool)
    ///   Jump     (trigger) fired on jump launch
    /// </summary>
    [RequireComponent(typeof(AnimalController))]
    public class AnimalAnimator : MonoBehaviour
    {
        [Tooltip("Leave empty to auto-find the Animator on this object or its children.")]
        [SerializeField] private Animator animator;

        [Header("Parameter names (match your Animator Controller)")]
        [SerializeField] private string speedParam = "Speed";
        [SerializeField] private string groundedParam = "Grounded";
        [SerializeField] private string jumpParam = "Jump";

        [Tooltip("Smoothing for the Speed parameter so blend trees don't snap.")]
        [SerializeField] private float speedDampTime = 0.1f;

        private AnimalController controller;
        private int speedHash;
        private int groundedHash;
        private int jumpHash;
        private bool hasSpeed;
        private bool hasGrounded;
        private bool hasJump;

        private void Awake()
        {
            controller = GetComponent<AnimalController>();
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (animator == null)
                return; // placeholder mode — no model yet, nothing to animate

            speedHash = Animator.StringToHash(speedParam);
            groundedHash = Animator.StringToHash(groundedParam);
            jumpHash = Animator.StringToHash(jumpParam);

            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.nameHash == speedHash && p.type == AnimatorControllerParameterType.Float) hasSpeed = true;
                else if (p.nameHash == groundedHash && p.type == AnimatorControllerParameterType.Bool) hasGrounded = true;
                else if (p.nameHash == jumpHash && p.type == AnimatorControllerParameterType.Trigger) hasJump = true;
            }
        }

        private void OnEnable() => controller.Jumped += OnJumped;
        private void OnDisable() => controller.Jumped -= OnJumped;

        private void OnJumped()
        {
            if (animator != null && hasJump)
                animator.SetTrigger(jumpHash);
        }

        private void Update()
        {
            if (animator == null)
                return;

            if (hasSpeed)
                animator.SetFloat(speedHash, controller.NormalizedSpeed, speedDampTime, Time.deltaTime);
            if (hasGrounded)
                animator.SetBool(groundedHash, controller.IsGrounded);
        }
    }
}
