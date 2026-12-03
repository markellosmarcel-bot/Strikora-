using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>Configurable lightweight steering foundation for teammates and opponents.</summary>
    [RequireComponent(typeof(AthleteController))]
    public sealed class SimpleTeamAI : MonoBehaviour
    {
        [SerializeField] private Transform ball;
        [SerializeField] private Transform homeAnchor;
        [SerializeField, Min(1f)] private float engageDistance = 12f;
        [SerializeField, Min(0.02f)] private float thinkInterval = 0.2f;
        [SerializeField] private bool pressBall = true;
        [SerializeField, Range(0.1f, 2f)] private float movementIntensity = 1f;
        private AthleteController athlete;
        private float nextThink;
        private Vector2 move;

        private void Awake() { athlete = GetComponent<AthleteController>(); }

        public void ApplyTactics(Transform ballTarget, Transform defensiveAnchor, float pressureDistance, bool press, float intensity)
        {
            ball = ballTarget;
            homeAnchor = defensiveAnchor;
            engageDistance = Mathf.Max(1f, pressureDistance);
            pressBall = press;
            movementIntensity = Mathf.Clamp(intensity, 0.1f, 2f);
            nextThink = 0f;
        }

        private void Update()
        {
            if (athlete == null) return;
            if (Time.time >= nextThink)
            {
                nextThink = Time.time + thinkInterval;
                Vector3 target = homeAnchor != null ? homeAnchor.position : transform.position;
                if (pressBall && ball != null && Vector3.Distance(transform.position, ball.position) < engageDistance)
                    target = ball.position;
                Vector3 delta = target - transform.position;
                move = new Vector2(delta.x, delta.z);
                if (move.sqrMagnitude > 1f) move.Normalize();
            }
            athlete.Move(move * movementIntensity, move.sqrMagnitude > 0.7f);
        }
    }
}