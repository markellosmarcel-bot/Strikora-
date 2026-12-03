using UnityEngine;
using Strikora.Gameplay;
namespace Strikora.Teams
{
    /// <summary>Applies a selected tactical profile to every AI athlete in a team hierarchy.</summary>
    public sealed class TeamTacticsController : MonoBehaviour
    {
        [SerializeField] private TacticalInstructions tactics;
        [SerializeField] private Transform ballTarget;
        [SerializeField] private Transform defensiveAnchor;
        public TacticalInstructions CurrentTactics => tactics;
        public void SetTactics(TacticalInstructions value)
        {
            if (value == null) return;
            tactics = value;
            Apply();
        }
        public void SetTargets(Transform ball, Transform anchor)
        {
            ballTarget = ball; defensiveAnchor = anchor; Apply();
        }
        public void Apply()
        {
            if (tactics == null) return;
            var athletes = GetComponentsInChildren<SimpleTeamAI>(true);
            foreach (var ai in athletes)
                ai.ApplyTactics(ballTarget, defensiveAnchor, tactics.ResolvePressureDistance(),
                    tactics.pressBall, tactics.ResolveMovementIntensity());
        }
        private void Start() { Apply(); }
    }
}