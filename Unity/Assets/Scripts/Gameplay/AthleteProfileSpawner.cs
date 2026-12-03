using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>Instantiates only properly rigged human athlete prefabs.</summary>
    public static class AthleteProfileSpawner
    {
        public static GameObject Spawn(AthleteProfile profile, Vector3 position, Quaternion rotation)
        {
            if (profile == null || profile.humanoidPrefab == null)
            {
                Debug.LogError("STRIKORA: missing athlete profile or humanoid prefab.");
                return null;
            }

            GameObject instance = Object.Instantiate(profile.humanoidPrefab, position, rotation);
            Animator animator = instance.GetComponentInChildren<Animator>(true);
            bool validHumanoid = animator != null && animator.avatar != null &&
                                 animator.avatar.isValid && animator.avatar.isHuman;
            if (!validHumanoid)
            {
                Debug.LogError("STRIKORA: rejected athlete prefab. A valid Humanoid Avatar is required: " +
                               profile.humanoidPrefab.name);
                Object.Destroy(instance);
                return null;
            }

            instance.name = string.IsNullOrWhiteSpace(profile.displayName)
                ? (string.IsNullOrWhiteSpace(profile.athleteId) ? profile.name : profile.athleteId)
                : profile.displayName;

            if (profile.animatorController != null)
                animator.runtimeAnimatorController = profile.animatorController;

            AthleteAppearance appearance = instance.GetComponentInChildren<AthleteAppearance>(true);
            if (appearance != null)
            {
                appearance.SetSkin(profile.skinMaterial);
                appearance.SetKit(profile.kitMaterial);
            }

            if (instance.GetComponent<CharacterController>() == null &&
                instance.GetComponentInChildren<CharacterController>(true) == null)
                instance.AddComponent<CharacterController>();

            if (instance.GetComponent<AthleteController>() == null)
                instance.AddComponent<AthleteController>();

            if (instance.GetComponent<AthleteBallActions>() == null)
                instance.AddComponent<AthleteBallActions>();

            return instance;
        }
    }
}
