using UnityEngine;
namespace Strikora.Teams {
 [CreateAssetMenu(fileName="Formation",menuName="STRIKORA/Formation")]
 public sealed class FormationDefinition : ScriptableObject {
  public string formationName="4-3-3";
  [Tooltip("Normalized pitch coordinates: x and z from -1 to 1.")]
  public Vector2[] playerPositions;
  public bool basketball;
  private void OnValidate() {
   if(playerPositions==null) return;
   for(int i=0;i<playerPositions.Length;i++) {
    playerPositions[i].x=Mathf.Clamp(playerPositions[i].x,-1f,1f);
    playerPositions[i].y=Mathf.Clamp(playerPositions[i].y,-1f,1f);
   }
  }
 }
}