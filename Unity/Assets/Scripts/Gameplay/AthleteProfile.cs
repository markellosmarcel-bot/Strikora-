using UnityEngine;
namespace Strikora.Gameplay {
 [CreateAssetMenu(fileName="AthleteProfile",menuName="STRIKORA/Athlete Profile")]
 public sealed class AthleteProfile : ScriptableObject {
  [Header("Identity")] public string athleteId; public string displayName;
  [Range(1,99)] public int overallRating=70;
  [Header("Gameplay")] [Range(1,99)] public int speed=70; [Range(1,99)] public int power=70; [Range(1,99)] public int technique=70;
  [Header("3D")] public GameObject humanoidPrefab; public Material skinMaterial; public Material kitMaterial; public RuntimeAnimatorController animatorController;
 }
}