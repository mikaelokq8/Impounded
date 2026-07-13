using UnityEngine;

namespace Impounded
{
    /// <summary>
    /// Smoothed chase camera for one player, rendering into a viewport rect
    /// (left or right half of the screen). Created entirely from code by
    /// CoopBootstrap — no camera objects need to exist in the scene.
    /// Fixed world yaw keeps controls intuitive for both players.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [Tooltip("Camera position relative to the target, in world axes.")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.5f, -6.5f);
        [Tooltip("Point above the target's feet the camera looks at.")]
        [SerializeField] private float lookHeight = 0.8f;
        [SerializeField] private float smoothTime = 0.18f;

        private Vector3 smoothVelocity;

        public static FollowCamera Create(string name, Transform target, Rect viewport, bool withAudioListener)
        {
            var go = new GameObject(name);
            var cam = go.AddComponent<Camera>();
            cam.rect = viewport;
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.1f;

            if (withAudioListener)
                go.AddComponent<AudioListener>();

            var follow = go.AddComponent<FollowCamera>();
            follow.target = target;
            follow.SnapToTarget();
            return follow;
        }

        public void SnapToTarget()
        {
            if (target == null)
                return;
            transform.position = target.position + offset;
            LookAtTarget();
            smoothVelocity = Vector3.zero;
        }

        private void LateUpdate()
        {
            if (target == null)
                return;
            transform.position = Vector3.SmoothDamp(transform.position, target.position + offset, ref smoothVelocity, smoothTime);
            LookAtTarget();
        }

        private void LookAtTarget()
        {
            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            Vector3 toTarget = lookPoint - transform.position;
            if (toTarget.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(toTarget, Vector3.up);
        }
    }
}
