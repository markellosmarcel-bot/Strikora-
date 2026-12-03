#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Strikora.Gameplay;
using Strikora.Teams;
using Strikora.Performance;
using Strikora.Localization;

namespace Strikora.Editor
{
    /// <summary>
    /// Creates editable football and basketball arena scene foundations.
    /// Scenes deliberately contain no fake athletes; real Humanoid team assets must be assigned.
    /// </summary>
    public static class StrikoraArenaSceneBuilder
    {
        private const string SceneFolder = "Assets/STRIKORA/Scenes";

        [MenuItem("STRIKORA/Scenes/Generate Football and Basketball Foundations")]
        public static void GenerateBoth()
        {
            EnsureFolder(SceneFolder);
            string football = BuildFootball();
            string basketball = BuildBasketball();
            RegisterDisabled(football);
            RegisterDisabled(basketball);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("STRIKORA: arena foundations generated. Assign team assets, humanoid prefabs, HUD and input, then enable scenes in Build Settings.");
        }

        private static string BuildFootball()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateLighting();
            CreateCamera(new Vector3(0f, 34f, -43f), new Vector3(48f, 0f, 0f));
            GameObject root = new GameObject("STRIKORA FOOTBALL ARENA");
            CreateBox("Pitch", new Vector3(0f, -0.25f, 0f), new Vector3(68f, 0.5f, 108f), root.transform);
            CreatePitchMarkings(root.transform);
            GameObject systems = new GameObject("Match Systems");
            MatchScoreboard scoreboard = systems.AddComponent<MatchScoreboard>();
            MatchClock clock = systems.AddComponent<MatchClock>();
            systems.AddComponent<StrikoraLocalization>();
            CreateFootballGoal("North Goal", new Vector3(0f, 0f, 51f), MatchSide.Away, root.transform, scoreboard);
            CreateFootballGoal("South Goal", new Vector3(0f, 0f, -51f), MatchSide.Home, root.transform, scoreboard);
            CreateStands(root.transform, 70f, 110f);
            MatchFlowController footballFlow = systems.AddComponent<MatchFlowController>();
            RuntimeMatchHUD footballHud = systems.AddComponent<RuntimeMatchHUD>();
            SetObjectReference(footballHud, "scoreboard", scoreboard);
            SetObjectReference(footballHud, "clock", clock);
            SetObjectReference(footballHud, "footballFlow", footballFlow);
            SportsBall footballBall = CreateBall(new Vector3(0f, 1f, 0f), systems.transform, "Football");
            TeamLineup homeLineup = CreateTeamAnchor("Home Team - Assign TeamLineup asset", new Vector3(0f, 0f, -43f), root.transform);
            SetObjectReference(footballHud, "homeLineup", homeLineup);
            SetObjectReference(homeLineup, "ballTarget", footballBall.transform);
            TeamLineup awayLineup = CreateTeamAnchor("Away Team - Assign TeamLineup asset", new Vector3(0f, 0f, 43f), root.transform);
            SetObjectReference(awayLineup, "ballTarget", footballBall.transform);
            systems.AddComponent<FootballMatchRules>();
            systems.AddComponent<PerformanceManager>();
            return SaveScene(scene, "STRIKORA_Football.unity");
        }

        private static string BuildBasketball()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateLighting();
            CreateCamera(new Vector3(0f, 23f, -29f), new Vector3(38f, 0f, 0f));
            GameObject root = new GameObject("STRIKORA BASKETBALL ARENA");
            CreateBox("Court", new Vector3(0f, -0.25f, 0f), new Vector3(30f, 0.5f, 56f), root.transform);
            CreateBasketballMarkings(root.transform);
            GameObject systems = new GameObject("Match Systems");
            MatchScoreboard scoreboard = systems.AddComponent<MatchScoreboard>();
            MatchClock clock = systems.AddComponent<MatchClock>();
            systems.AddComponent<StrikoraLocalization>();
            CreateBasketballHoop("North Basket - Away scores", new Vector3(0f, 3.05f, 25.4f), MatchSide.Away, root.transform, scoreboard);
            CreateBasketballHoop("South Basket - Home scores", new Vector3(0f, 3.05f, -25.4f), MatchSide.Home, root.transform, scoreboard);
            CreateStands(root.transform, 34f, 62f);
            BasketballMatchFlowController flow = systems.AddComponent<BasketballMatchFlowController>();
            SerializedObject flowData = new SerializedObject(flow);
            flowData.FindProperty("scoreboard").objectReferenceValue = scoreboard;
            flowData.ApplyModifiedPropertiesWithoutUndo();
            RuntimeMatchHUD basketballHud = systems.AddComponent<RuntimeMatchHUD>();
            SetObjectReference(basketballHud, "scoreboard", scoreboard);
            SetObjectReference(basketballHud, "clock", clock);
            SetObjectReference(basketballHud, "basketballFlow", flow);
            SetBoolReference(basketballHud, "basketballMode", true);
            SportsBall basketballBall = CreateBall(new Vector3(0f, 1.2f, 0f), systems.transform, "Basketball");
            TeamLineup homeLineup = CreateTeamAnchor("Home Five - Assign TeamLineup asset", new Vector3(0f, 0f, -20f), root.transform);
            SetObjectReference(basketballHud, "homeLineup", homeLineup);
            SetObjectReference(homeLineup, "ballTarget", basketballBall.transform);
            SetBoolReference(homeLineup, "basketballMode", true);
            TeamLineup awayLineup = CreateTeamAnchor("Away Five - Assign TeamLineup asset", new Vector3(0f, 0f, 20f), root.transform);
            SetObjectReference(awayLineup, "ballTarget", basketballBall.transform);
            SetBoolReference(awayLineup, "basketballMode", true);
            systems.AddComponent<PerformanceManager>();
            return SaveScene(scene, "STRIKORA_Basketball.unity");
        }

        private static void CreateLighting()
        {
            GameObject lightObject = new GameObject("Arena Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.54f);
        }

        private static void CreateCamera(Vector3 position, Vector3 rotation)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 250f;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<FollowCamera>();
            cameraObject.transform.position = position;
            cameraObject.transform.rotation = Quaternion.Euler(rotation);
        }

        private static void CreatePitchMarkings(Transform parent)
        {
            float y = 0.015f;
            CreateBox("Touchline North", new Vector3(0f, y, 53f), new Vector3(66f, 0.03f, 0.16f), parent);
            CreateBox("Touchline South", new Vector3(0f, y, -53f), new Vector3(66f, 0.03f, 0.16f), parent);
            CreateBox("Touchline East", new Vector3(33f, y, 0f), new Vector3(0.16f, 0.03f, 106f), parent);
            CreateBox("Touchline West", new Vector3(-33f, y, 0f), new Vector3(0.16f, 0.03f, 106f), parent);
            CreateBox("Halfway Line", new Vector3(0f, y, 0f), new Vector3(66f, 0.03f, 0.16f), parent);
            CreateBox("Centre Circle Marker", new Vector3(0f, y, 0f), new Vector3(0.18f, 0.03f, 0.18f), parent);
            CreateBox("North Penalty Area Front", new Vector3(0f, y, 35f), new Vector3(40f, 0.03f, 0.16f), parent);
            CreateBox("South Penalty Area Front", new Vector3(0f, y, -35f), new Vector3(40f, 0.03f, 0.16f), parent);
        }

        private static void CreateFootballGoal(string name, Vector3 center, MatchSide scoringSide, Transform parent, MatchScoreboard scoreboard)
        {
            Transform goal = new GameObject(name).transform;
            goal.SetParent(parent, false);
            goal.localPosition = center;
            CreateBox("Left Post", new Vector3(-3.7f, 1.2f, 0f), new Vector3(0.18f, 2.4f, 0.18f), goal);
            CreateBox("Right Post", new Vector3(3.7f, 1.2f, 0f), new Vector3(0.18f, 2.4f, 0.18f), goal);
            CreateBox("Crossbar", new Vector3(0f, 2.4f, 0f), new Vector3(7.5f, 0.18f, 0.18f), goal);
            GameObject volume = new GameObject("Goal Scoring Volume");
            volume.transform.SetParent(goal, false);
            volume.transform.localPosition = new Vector3(0f, 1.2f, 0.9f);
            BoxCollider trigger = volume.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(7.2f, 2.2f, 1.8f);
            GoalScoringTrigger scoring = volume.AddComponent<GoalScoringTrigger>();
            SetReference(scoring, "scoringSide", (int)scoringSide);
            SetObjectReference(scoring, "scoreboard", scoreboard);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        private static void CreateBasketballMarkings(Transform parent)
        {
            float y = 0.02f;
            CreateBox("Sideline East", new Vector3(14.7f, y, 0f), new Vector3(0.15f, 0.03f, 55f), parent);
            CreateBox("Sideline West", new Vector3(-14.7f, y, 0f), new Vector3(0.15f, 0.03f, 55f), parent);
            CreateBox("Baseline North", new Vector3(0f, y, 27.4f), new Vector3(29.4f, 0.03f, 0.15f), parent);
            CreateBox("Baseline South", new Vector3(0f, y, -27.4f), new Vector3(29.4f, 0.03f, 0.15f), parent);
            CreateBox("Half Court Line", new Vector3(0f, y, 0f), new Vector3(29.4f, 0.03f, 0.15f), parent);
        }

        private static void CreateBasketballHoop(string name, Vector3 center, MatchSide scoringSide, Transform parent, MatchScoreboard scoreboard)
        {
            Transform assembly = new GameObject(name).transform;
            assembly.SetParent(parent, false);
            assembly.localPosition = center;
            CreateBox("Support", new Vector3(0f, -1.1f, 1.1f), new Vector3(0.25f, 3.8f, 0.25f), assembly);
            CreateBox("Backboard", new Vector3(0f, 0.05f, 0.85f), new Vector3(1.8f, 1.05f, 0.12f), assembly);
            GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rim.name = "Rim Visual";
            rim.transform.SetParent(assembly, false);
            rim.transform.localPosition = new Vector3(0f, -0.35f, 0f);
            rim.transform.localScale = new Vector3(0.48f, 0.035f, 0.48f);
            Collider visualCollider = rim.GetComponent<Collider>();
            if (visualCollider != null) Object.DestroyImmediate(visualCollider);

            GameObject triggerObject = new GameObject("Basket Scoring Trigger");
            triggerObject.transform.SetParent(assembly, false);
            triggerObject.transform.localPosition = new Vector3(0f, -0.62f, 0f);
            BoxCollider trigger = triggerObject.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(0.75f, 0.55f, 0.75f);
            BasketballHoop hoop = triggerObject.AddComponent<BasketballHoop>();
            SetReference(hoop, "scoringSide", (int)scoringSide);
            SetObjectReference(hoop, "scoreboard", scoreboard);
        }

        private static SportsBall CreateBall(Vector3 position, Transform parent, string label)
        {
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = label + " - Assign sport material";
            ball.transform.SetParent(parent, false);
            ball.transform.position = position;
            ball.transform.localScale = Vector3.one * (label == "Football" ? 0.72f : 0.48f);
            Rigidbody body = ball.AddComponent<Rigidbody>();
            body.mass = label == "Football" ? 0.43f : 0.62f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            return ball.AddComponent<SportsBall>();
        }

        private static TeamLineup CreateTeamAnchor(string name, Vector3 position, Transform parent)
        {
            GameObject anchor = new GameObject(name);
            anchor.transform.SetParent(parent, false);
            anchor.transform.localPosition = position;
            return anchor.AddComponent<TeamLineup>();
        }

        private static void CreateStands(Transform parent, float width, float length)
        {
            for (int tier = 0; tier < 3; tier++)
            {
                float height = 1.1f + tier * 1.15f;
                float depth = 3.5f;
                CreateBox("East Stand Tier " + (tier + 1),
                    new Vector3(width * 0.5f + 2f + tier * 1.5f, height, 0f),
                    new Vector3(depth, 1.2f, length), parent);
                CreateBox("West Stand Tier " + (tier + 1),
                    new Vector3(-width * 0.5f - 2f - tier * 1.5f, height, 0f),
                    new Vector3(depth, 1.2f, length), parent);
            }
        }

        private static GameObject CreateBox(string name, Vector3 position, Vector3 scale, Transform parent)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
            return box;
        }

        private static void SetReference(Object target, string propertyName, int enumValue)
        {
            SerializedObject data = new SerializedObject(target);
            SerializedProperty property = data.FindProperty(propertyName);
            if (property != null && property.propertyType == SerializedPropertyType.Enum)
                property.enumValueIndex = enumValue;
            data.ApplyModifiedPropertiesWithoutUndo();
        }


        private static void SetBoolReference(Object target, string propertyName, bool value)
        {
            SerializedObject data = new SerializedObject(target);
            SerializedProperty property = data.FindProperty(propertyName);
            if (property != null && property.propertyType == SerializedPropertyType.Boolean)
                property.boolValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetObjectReference(Object target, string propertyName, Object value)
        {
            SerializedObject data = new SerializedObject(target);
            SerializedProperty property = data.FindProperty(propertyName);
            if (property != null && property.propertyType == SerializedPropertyType.ObjectReference)
                property.objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string SaveScene(Scene scene, string fileName)
        {
            string path = SceneFolder + "/" + fileName;
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static void RegisterDisabled(string path)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (!scenes.Any(scene => scene.path == path))
                scenes.Add(new EditorBuildSettingsScene(path, false));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif
