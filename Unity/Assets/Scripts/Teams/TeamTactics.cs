using UnityEngine;

namespace Strikora.Teams {
    public enum PressingStyle { LowBlock, Balanced, HighPress }
    public enum BuildUpStyle { Direct, Balanced, Possession }
    public enum DefensiveLine { Deep, Standard, High }
    [CreateAssetMenu(fileName = "TeamTactics", menuName = "STRIKORA/Team Tactics")]
    public sealed class TeamTactics : ScriptableObject {
        [Range(0f, 1f)] public float attackingWidth = 0.5f;
        [Range(0f, 1f)] public float tempo = 0.5f;
        [Range(0f, 1f)] public float aggression = 0.5f;
        public PressingStyle pressing = PressingStyle.Balanced;
        public BuildUpStyle buildUp = BuildUpStyle.Balanced;
        public DefensiveLine defensiveLine = DefensiveLine.Standard;
        [TextArea] public string coachNotes;
    }
}