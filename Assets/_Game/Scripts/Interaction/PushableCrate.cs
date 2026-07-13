using System.Collections;
using UnityEngine;

namespace Impounded
{
    /// <summary>
    /// A heavy crate only the dog can shove. Each shove slides it one step away
    /// from the dog, snapped to the world axes, if nothing blocks the target
    /// spot. Deterministic (no physics), so puzzles stay solvable and crates
    /// never end up wedged at odd angles.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PushableCrate : Interactable
    {
        [SerializeField] private float slideDistance = 1.5f;
        [SerializeField] private float slideDuration = 0.5f;

        private Collider crateCollider;
        private bool sliding;

        private void Reset() => allowedAnimal = AnimalKind.Dog;

        private void Awake() => crateCollider = GetComponent<Collider>();

        public override bool CanInteract(Interactor who) => base.CanInteract(who) && !sliding;

        public override void Interact(Interactor who)
        {
            Vector3 away = transform.position - who.transform.position;
            away.y = 0f;
            Vector3 direction = Mathf.Abs(away.x) >= Mathf.Abs(away.z)
                ? new Vector3(Mathf.Sign(away.x), 0f, 0f)
                : new Vector3(0f, 0f, Mathf.Sign(away.z));

            if (IsBlocked(direction))
                return;

            StartCoroutine(Slide(direction));
        }

        private bool IsBlocked(Vector3 direction)
        {
            Bounds bounds = crateCollider.bounds;
            Vector3 targetCenter = bounds.center + direction * slideDistance;
            Collider[] overlaps = Physics.OverlapBox(targetCenter, bounds.extents * 0.9f, transform.rotation);
            foreach (Collider overlap in overlaps)
            {
                if (overlap == crateCollider || overlap.isTrigger)
                    continue;
                return true;
            }
            return false;
        }

        private IEnumerator Slide(Vector3 direction)
        {
            sliding = true;
            Vector3 start = transform.position;
            Vector3 end = start + direction * slideDistance;
            float elapsed = 0f;
            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / slideDuration));
                transform.position = Vector3.Lerp(start, end, t);
                yield return null;
            }
            transform.position = end;
            sliding = false;
        }
    }
}
