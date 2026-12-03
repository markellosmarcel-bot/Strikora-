using UnityEngine;
using Strikora.Performance;

namespace Strikora.Gameplay
{
    /// <summary>Legacy training bootstrap. Real humanoid prefabs are mandatory; no capsule fallback.</summary>
    public sealed class MatchBootstrap : MonoBehaviour
    {
        [SerializeField] private Material pitchMaterial;
        [SerializeField] private GameObject humanoidAthletePrefab;
        [SerializeField, Min(1)] private int athletesPerSide = 5;

        private void Start()
        {
            if (FindFirstObjectByType<PerformanceManager>() == null)
                new GameObject("STRIKORA Performance").AddComponent<PerformanceManager>();

            if (humanoidAthletePrefab == null)
            {
                Debug.LogError("STRIKORA: training bootstrap stopped. Assign a real rigged Humanoid prefab; placeholder capsules are disabled.");
                return;
            }

            CreatePitch();
            SpawnTeam(new Vector3(-8f, 0f, 0f), "Home");
            SpawnTeam(new Vector3(8f, 0f, 0f), "Away");
        }

        private void CreatePitch()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Training Pitch";
            ground.transform.localScale = new Vector3(2.2f, 1f, 3.4f);
            if (pitchMaterial != null) ground.GetComponent<Renderer>().sharedMaterial = pitchMaterial;

            GameObject lightObject = new GameObject("Match Directional Light");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.transform.position = new Vector3(0f, 22f, -25f);
                camera.transform.rotation = Quaternion.Euler(42f, 0f, 0f);
            }
        }

        private void SpawnTeam(Vector3 center, string teamName)
        {
            for (int i = 0; i < athletesPerSide; i++)
            {
                Vector3 position = center + new Vector3((i % 3 - 1) * 3f, 0f, (i / 3) * 5f - 4f);
                GameObject athlete = Instantiate(humanoidAthletePrefab, position, Quaternion.identity);
                Animator animator = athlete.GetComponentInChildren<Animator>(true);
                if (animator == null || animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
                {
                    Debug.LogError("STRIKORA: rejected non-Humanoid athlete prefab: " + humanoidAthletePrefab.name);
                    Destroy(athlete);
                    continue;
                }

                athlete.name = teamName + " Athlete " + (i + 1);
                if (athlete.GetComponent<CharacterController>() == null) athlete.AddComponent<CharacterController>();
                if (athlete.GetComponent<AthleteController>() == null) athlete.AddComponent<AthleteController>();
            }
        }
    }
}