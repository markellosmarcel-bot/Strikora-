using UnityEngine;
namespace Strikora.Teams
{
    public enum TeamPressing { Low, Balanced, High }
    public enum TeamAttackingStyle { Possession, Balanced, Direct }
    [CreateAssetMenu(fileName="Tactics",menuName="STRIKORA/Team Tactics")]
    public sealed class TacticalInstructions : ScriptableObject
    {
        public string tacticsName = "Balanced";
        public TeamPressing pressing = TeamPressing.Balanced;
        public TeamAttackingStyle attacking = TeamAttackingStyle.Balanced;
        [Range(0.1f,2f)] public float movementIntensity = 1f;
        [Min(1f)] public float pressureDistance = 12f;
        public bool pressBall = true;
        [Range(0f,1f)] public float defensiveLine = 0.5f;
        [Range(0f,1f)] public float attackingWidth = 0.5f;
        public float ResolvePressureDistance()
        {
            switch (pressing)
            {
                case TeamPressing.Low: return pressureDistance * 0.65f;
                case TeamPressing.High: return pressureDistance * 1.5f;
                default: return pressureDistance;
            }
        }
        public float ResolveMovementIntensity()
        {
            float styleFactor = attacking == TeamAttackingStyle.Direct ? 1.1f :
                attacking == TeamAttackingStyle.Possession ? 0.9f : 1f;
            return Mathf.Clamp(movementIntensity * styleFactor, 0.1f, 2f);
        }
    }
}