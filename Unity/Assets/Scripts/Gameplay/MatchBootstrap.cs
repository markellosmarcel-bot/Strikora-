using UnityEngine;
using Strikora.Performance;

namespace Strikora.Gameplay
{
    /// <summary>Creates a lightweight training pitch and hooks up the runtime performance manager.</summary>
    public sealed class MatchBootstrap : MonoBehaviour
    {
        [SerializeField] private Material pitchMaterial;
        [SerializeField] private GameObject humanoidAthletePrefab;
        [SerializeField] private int athletesPerSide = 5;
        [SerializeField] private bool allowPlaceholderCapsulesInEditor = true;

        private void Start()
        {
            if (FindFirstObjectByType<PerformanceManager>() == null)
                new GameObject("STRIKORA Performance").AddComponent<PerformanceManager>();

            CreatePitch();
            SpawnTeam(new Vector3(-8f, 0f, 0f), new Color(0.12f, 0.38f, 0.95f));
            SpawnTeam(new Vector3(8f, 0f, 0f), new Color(0.9f, 0.18f, 0.12f));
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

        private void SpawnTeam(Vector3 center, Color fallbackColor)
        {
            for (int i = 0; i < athletesPerSide; i++)
            {
                Vector3 position = center + new Vector3((i % 3 - 1) * 3f, 0f, (i / 3) * 5f - 4f);
                GameObject athlete;
                if (humanoidAthletePrefab != null)
                    athlete = Instantiate(humanoidAthletePrefab, position, Quaternion.identity);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                else if (allowPlaceholderCapsulesInEditor)
                {
                    athlete = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    athlete.transform.position = position;
                    var renderer = athlete.GetComponent<Renderer>();
                    renderer.sharedMaterial = new Material(Shader.Find("Standard"));
                    renderer.sharedMaterial.color = fallbackColor;
                    Debug.LogWarning("STRIKORA development placeholder active; assign real Humanoid prefabs before release.");
                }
                else return;
#else
                else
                {
                    Debug.LogError("STRIKORA release blocked: assign a real Humanoid athlete prefab.");
                    return;
                }
#endif
                athlete.name = (center.x < 0 ? "Home Athlete " : "Away Athlete ") + (i + 1);
                if (athlete.GetComponent<CharacterController>() == null) athlete.AddComponent<CharacterController>();
                if (athlete.GetComponent<AthleteController>() == null) athlete.AddComponent<AthleteController>();
            }
        }
    }
}