using UnityEngine;
namespace Strikora.Gameplay {
 public sealed class AthleteAppearance : MonoBehaviour {
  [SerializeField] private Renderer[] skinRenderers, kitRenderers;
  [SerializeField] private Material skinMaterial, kitMaterial;
  private void Awake() => Apply();
  public void Apply() { ApplyTo(skinRenderers, skinMaterial); ApplyTo(kitRenderers, kitMaterial); }
  public void SetSkin(Material value) { skinMaterial=value; ApplyTo(skinRenderers,value); }
  public void SetKit(Material value) { kitMaterial=value; ApplyTo(kitRenderers,value); }
  private static void ApplyTo(Renderer[] targets, Material material) {
   if(material==null || targets==null) return;
   foreach(var target in targets) if(target!=null) {
    var slots=target.sharedMaterials;
    for(int i=0;i<slots.Length;i++) slots[i]=material;
    target.sharedMaterials=slots;
   }
  }
 }
}