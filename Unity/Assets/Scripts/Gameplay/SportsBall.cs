using UnityEngine;

namespace Strikora.Gameplay
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class SportsBall : MonoBehaviour
    {
        [SerializeField] private float footballImpulse = 9f;
        [SerializeField] private float basketballImpulse = 8f;
        [SerializeField] private float lift = 2.2f;
        [SerializeField] private float maxSpeed = 24f;
        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.maxAngularVelocity = 30f;
        }

        public void Kick(Vector3 direction, bool basketball)
        {
            float force = basketball ? basketballImpulse : footballImpulse;
            Vector3 impulse = direction.normalized * force + Vector3.up * lift;
            body.AddForce(impulse, ForceMode.Impulse);
        }

        private void FixedUpdate()
        {
            if (body.velocity.sqrMagnitude > maxSpeed * maxSpeed)
                body.velocity = body.velocity.normalized * maxSpeed;
        }

        public void ResetBall(Vector3 position)
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = position;
        }
    }
}