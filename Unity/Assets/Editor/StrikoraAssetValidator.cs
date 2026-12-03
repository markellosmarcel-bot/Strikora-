#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
namespace Strikora.Editor {
 public static class StrikoraAssetValidator {
  [MenuItem("STRIKORA/Validate Human Athlete Assets")]
  public static void Validate() {
   var guids=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Characters"});
   int passed=0,failed=0;
   foreach(var guid in guids) {
    var path=AssetDatabase.GUIDToAssetPath(guid);
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
    var animator=prefab.GetComponentInChildren<Animator>(true);
    var meshes=prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
    var lod=prefab.GetComponentInChildren<LODGroup>(true);
    bool valid=animator!=null && animator.avatar!=null && animator.avatar.isValid && animator.avatar.isHuman && meshes.Length>0 && lod!=null;
    if(valid) { passed++; Debug.Log("STRIKORA asset OK: "+path); }
    else { failed++; Debug.LogError("Incomplete athlete prefab: "+path+"; require Humanoid Avatar, skinned mesh and LODGroup."); }
   }
   Debug.Log("STRIKORA validation: passed "+passed+", failed "+failed+", found "+guids.Length);
   if(guids.Length==0) Debug.LogWarning("No athlete prefabs. Add licensed human models under Assets/Characters.");
  }
 }
}
#endif