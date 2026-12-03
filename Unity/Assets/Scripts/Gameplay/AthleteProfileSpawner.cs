using UnityEngine;
namespace Strikora.Gameplay {
 public static class AthleteProfileSpawner {
  public static GameObject Spawn(AthleteProfile profile, Vector3 position, Quaternion rotation) {
   if(profile==null || profile.humanoidPrefab==null) { Debug.LogError("STRIKORA: missing athlete profile/prefab"); return null; }
   var instance=Object.Instantiate(profile.humanoidPrefab,position,rotation);
   instance.name=string.IsNullOrWhiteSpace(profile.displayName)?profile.athleteId:profile.displayName;
   var animator=instance.GetComponentInChildren<Animator>();
   if(animator==null || !animator.isHuman) Debug.LogError("STRIKORA: athlete must have a valid Humanoid Animator.");
   else if(profile.animatorController!=null) animator.runtimeAnimatorController=profile.animatorController;
   var appearance=instance.GetComponent<AthleteAppearance>();
   if(appearance!=null) { appearance.SetSkin(profile.skinMaterial); appearance.SetKit(profile.kitMaterial); }
   if(instance.GetComponent<CharacterController>()==null) instance.AddComponent<CharacterController>();
   if(instance.GetComponent<AthleteController>()==null) instance.AddComponent<AthleteController>();
   return instance;
  }
 }
}