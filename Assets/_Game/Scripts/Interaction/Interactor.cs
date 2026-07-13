using UnityEngine;
using UnityEngine.InputSystem;

namespace Impounded
{
    /// <summary>
    /// Lets an animal use nearby Interactables with the Interact button
    /// (P1: E / P2: Right Shift / gamepad West). Picks the closest eligible
    /// interactable within range on each press.
    /// </summary>
    [RequireComponent(typeof(AnimalController))]
    [RequireComponent(typeof(PlayerInput))]
    public class Interactor : MonoBehaviour
    {
        [SerializeField] private float interactRadius = 1.8f;

        private AnimalController animal;
        private InputAction interactAction;

        public AnimalKind Kind => animal.Kind;
        public AnimalController Animal => animal;

        private void Awake()
        {
            animal = GetComponent<AnimalController>();
        }

        private void OnEnable()
        {
            var playerInput = GetComponent<PlayerInput>();
            if (playerInput.actions != null)
                interactAction = playerInput.actions["Interact"];
        }

        private void Update()
        {
            if (interactAction != null && interactAction.WasPressedThisFrame())
                TryInteract();
        }

        private void TryInteract()
        {
            Vector3 center = transform.position + Vector3.up * 0.5f;
            Collider[] hits = Physics.OverlapSphere(center, interactRadius);

            Interactable best = null;
            float bestDistance = float.MaxValue;
            foreach (Collider hit in hits)
            {
                var interactable = hit.GetComponentInParent<Interactable>();
                if (interactable == null || !interactable.CanInteract(this))
                    continue;

                float distance = (hit.ClosestPoint(center) - center).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = interactable;
                }
            }

            if (best != null)
                best.Interact(this);
        }
    }
}
