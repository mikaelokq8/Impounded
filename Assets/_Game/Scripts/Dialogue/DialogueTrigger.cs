using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

namespace Impounded
{
    /// <summary>
    /// Starts a Yarn dialogue node either when animals enter a trigger volume
    /// (optionally requiring BOTH animals — this is a co-op story after all)
    /// or when Play() is called from a UnityEvent (e.g. a PawSwitch).
    /// </summary>
    public class DialogueTrigger : MonoBehaviour
    {
        [SerializeField] private DialogueRunner runner;
        [SerializeField] private string nodeName = "Act1_Meeting";
        [SerializeField] private bool requireBothAnimals = true;
        [SerializeField] private bool playOnce = true;

        private readonly HashSet<AnimalController> occupants = new HashSet<AnimalController>();
        private bool played;

        private void OnTriggerEnter(Collider other)
        {
            var animal = other.GetComponentInParent<AnimalController>();
            if (animal == null)
                return;
            occupants.Add(animal);
            TryPlayFromZone();
        }

        private void OnTriggerExit(Collider other)
        {
            var animal = other.GetComponentInParent<AnimalController>();
            if (animal != null)
                occupants.Remove(animal);
        }

        private void TryPlayFromZone()
        {
            if (requireBothAnimals && occupants.Count < 2)
                return;
            Play();
        }

        /// <summary>Start the dialogue directly — wire this to UnityEvents.</summary>
        public void Play()
        {
            if (played && playOnce)
                return;
            if (runner == null)
            {
                Debug.LogError($"{name}: DialogueTrigger has no DialogueRunner assigned.", this);
                return;
            }
            if (runner.IsDialogueRunning)
                return;

            played = true;
            runner.StartDialogue(nodeName);
        }
    }
}
