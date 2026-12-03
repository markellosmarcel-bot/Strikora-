using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>Football goal trigger. Assign the side that receives the goal.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class GoalScoringTrigger : MonoBehaviour
    {
        [SerializeField] private MatchSide scoringSide = MatchSide.Home;
        [SerializeField] private MatchScoreboard scoreboard;

        private void Reset()
        {
            Collider goalVolume = GetComponent<Collider>();
            goalVolume.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<SportsBall>() == null || scoreboard == null) return;
            if (scoringSide == MatchSide.Home) scoreboard.AddHome(1);
            else scoreboard.AddAway(1);
        }
    }
}