using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>Lightweight steering foundation for training opponents and teammates.</summary>
    [RequireComponent(typeof(AthleteController))]
    public sealed class SimpleTeamAI : MonoBehaviour
    {
        [SerializeField] private Transform ball;
        [SerializeField] private Transform homeAnchor;
        [SerializeField] private float engageDistance = 12f;
        [SerializeField] private float thinkInterval = 0.2f;
        [SerializeField] private bool pressBall = true;
        private AthleteController athlete;
        private float nextThink;
        private Vector2 move;

        private void Awake() { athlete = GetComponent<AthleteController>(); }

        private void Update()
        {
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
            athlete.Move(move, move.sqrMagnitude > 0.7f);
        }
    }
}