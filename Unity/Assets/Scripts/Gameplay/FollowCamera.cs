using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>LateUpdate camera follow with smoothed position and look target.</summary>
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -11f);
        [SerializeField, Range(1f, 20f)] private float positionDamping = 8f;
        [SerializeField, Range(1f, 20f)] private float lookDamping = 10f;

        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.position + target.TransformDirection(offset);
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * positionDamping);
            Quaternion look = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * lookDamping);
        }
    }
}