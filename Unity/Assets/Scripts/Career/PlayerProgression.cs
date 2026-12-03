using UnityEngine;
using Strikora.Gameplay;

namespace Strikora.Career {
    [CreateAssetMenu(fileName = "PlayerProgression", menuName = "STRIKORA/Player Progression")]
    public sealed class PlayerProgression : ScriptableObject {
        [Range(1, 99)] public int overall = 60;
        [Range(1, 99)] public int potential = 85;
        [Min(0)] public int developmentPoints;
        public bool TryTrain(int cost, int improvement = 1) {
            if (cost < 1 || improvement < 1 || developmentPoints < cost || overall >= potential) return false;
            developmentPoints -= cost;
            overall = Mathf.Min(potential, overall + improvement);
            return true;
        }
        public void AwardDevelopmentPoints(int amount) { developmentPoints = Mathf.Max(0, developmentPoints + amount); }
    }
}