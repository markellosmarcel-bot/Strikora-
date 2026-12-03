using UnityEngine;
using Strikora.Gameplay;
namespace Strikora.Teams {
 [CreateAssetMenu(fileName="Team",menuName="STRIKORA/Team")]
 public sealed class TeamDefinition : ScriptableObject {
  public string teamId;
  public string displayName;
  public Sprite crest;
  public Material homeKit;
  public Material awayKit;
  public AthleteProfile[] roster;
 }
}