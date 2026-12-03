using UnityEngine;
using System;

namespace Strikora.Gameplay
{
    /// <summary>Scores only a descending ball crossing the hoop trigger.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class BasketballHoop : MonoBehaviour
    {
        public event Action<int> OnScore;
        [SerializeField, Min(1)] private int points = 2;
        [SerializeField] private MatchSide scoringSide = MatchSide.Home;
        [SerializeField] private MatchScoreboard scoreboard;
        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            SportsBall ball = other.GetComponentInParent<SportsBall>();
            if (ball == null) return;
            Rigidbody body = ball.GetComponent<Rigidbody>();
            if (body == null || body.velocity.y >= -0.05f) return;

            if (scoreboard != null)
            {
                if (scoringSide == MatchSide.Home) scoreboard.AddHome(points);
                else scoreboard.AddAway(points);
            }
            OnScore?.Invoke(points);
        }
    }
}