using System.Collections;
using UnityEngine;

namespace Impounded
{
    /// <summary>
    /// A gate that slides open (default: down into the floor) when Open() is
    /// called — typically wired from a PawSwitch's Activated event.
    /// </summary>
    public class SlidingGate : MonoBehaviour
    {
        [SerializeField] private Vector3 openOffset = new Vector3(0f, -2.8f, 0f);
        [SerializeField] private float openDuration = 1.4f;

        private bool open;

        public void Open()
        {
            if (open)
                return;
            open = true;
            StartCoroutine(SlideOpen());
        }

        private IEnumerator SlideOpen()
        {
            Vector3 start = transform.position;
            Vector3 end = start + openOffset;
            float elapsed = 0f;
            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / openDuration));
                transform.position = Vector3.Lerp(start, end, t);
                yield return null;
            }
            transform.position = end;
        }
    }
}
