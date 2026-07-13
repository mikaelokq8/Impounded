using UnityEngine;

namespace Impounded
{
    /// <summary>
    /// Base class for anything an animal can use with the Interact button.
    /// Each interactable is restricted to one animal — that restriction is the
    /// heart of the co-op design (see DESIGN.md puzzle rule).
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        [Tooltip("Which animal can use this.")]
        [SerializeField] protected AnimalKind allowedAnimal;

        public virtual bool CanInteract(Interactor who) => who.Kind == allowedAnimal;

        public abstract void Interact(Interactor who);
    }
}
