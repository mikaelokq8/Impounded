using UnityEngine;
using UnityEngine.Events;

namespace Impounded
{
    /// <summary>
    /// A switch only the cat can press. Fires a UnityEvent so it can be wired
    /// to anything in the inspector (open a gate, start dialogue, ...).
    /// </summary>
    public class PawSwitch : Interactable
    {
        [SerializeField] private bool singleUse = true;
        [Tooltip("Optional visual that gets pressed down when activated.")]
        [SerializeField] private Transform pressVisual;
        [SerializeField] private float pressDepth = 0.08f;
        [SerializeField] private UnityEvent activated;

        private bool used;

        private void Reset() => allowedAnimal = AnimalKind.Cat;

        public override bool CanInteract(Interactor who) => base.CanInteract(who) && !(singleUse && used);

        public override void Interact(Interactor who)
        {
            used = true;
            if (pressVisual != null)
                pressVisual.localPosition += Vector3.down * pressDepth;
            activated.Invoke();
        }
    }
}
