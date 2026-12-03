using UnityEngine;
using System.Collections.Generic;
using Strikora.Gameplay;

namespace Strikora.Teams
{
    [System.Serializable]
    public sealed class LineupSlot
    {
        public int rosterIndex;
        public Vector2 normalizedPosition;
    }

    public sealed class TeamLineup : MonoBehaviour
    {
        [SerializeField] private TeamDefinition team;
        [SerializeField] private FormationDefinition formation;
        [SerializeField] private Transform playerRoot;
        [SerializeField] private Vector2 pitchHalfSize = new Vector2(24f, 38f);
        [SerializeField] private Transform ballTarget;
        [SerializeField] private bool basketballMode;

        private readonly List<GameObject> spawned = new List<GameObject>();
        private readonly Dictionary<string, GameObject> activeById = new Dictionary<string, GameObject>();
        private readonly HashSet<string> benchIds = new HashSet<string>();

        public TeamDefinition Team => team;
        public GameObject GetFirstActivePlayer() => spawned.Count > 0 ? spawned[0] : null;
        public GameObject GetPlayer(string athleteId) =>
            !string.IsNullOrEmpty(athleteId) && activeById.TryGetValue(athleteId, out GameObject player) ? player : null;

        private void Start()
        {
            if (team != null && formation != null) SpawnLineup();
        }

        public void Configure(TeamDefinition value, FormationDefinition shape)
        {
            team = value;
            formation = shape;
        }

        public void ConfigureBallTarget(Transform target) { ballTarget = target; }
        public void ConfigureSport(bool isBasketball) { basketballMode = isBasketball; }

        private void AttachBasicAI(GameObject player)
        {
            if (player == null) return;
            AthleteBallActions actions = player.GetComponent<AthleteBallActions>();
            if (actions != null) actions.SetBasketballMode(basketballMode);
            SimpleTeamAI ai = player.GetComponent<SimpleTeamAI>();
            if (ai == null) ai = player.AddComponent<SimpleTeamAI>();
            ai.ApplyTactics(ballTarget, player.transform, 14f, true, 0.72f);
        }

        public void Clear()
        {
            foreach (var player in spawned)
                if (player != null) Destroy(player);
            spawned.Clear();
            activeById.Clear();
            benchIds.Clear();
        }

        public void SpawnLineup()
        {
            Clear();
            if (team == null || formation == null || team.roster == null ||
                formation.playerPositions == null || formation.playerPositions.Length == 0)
            {
                Debug.LogError("STRIKORA: team, formation, roster or formation positions missing.");
                return;
            }

            int activeSlots = Mathf.Min(team.roster.Length, formation.playerPositions.Length);
            Transform parent = playerRoot != null ? playerRoot : transform;
            var seenIds = new HashSet<string>();

            for (int i = 0; i < team.roster.Length; i++)
            {
                AthleteProfile profile = team.roster[i];
                if (profile == null) continue;

                string id = GetId(profile);
                if (string.IsNullOrWhiteSpace(id) || !seenIds.Add(id))
                {
                    Debug.LogWarning("STRIKORA: duplicate or empty athlete ID skipped in roster: " + profile.name);
                    continue;
                }

                if (i >= activeSlots)
                {
                    benchIds.Add(id);
                    continue;
                }

                Vector2 p = formation.playerPositions[i];
                Vector3 localPosition = new Vector3(p.x * pitchHalfSize.x, 0f, p.y * pitchHalfSize.y);
                GameObject player = AthleteProfileSpawner.Spawn(profile, parent.TransformPoint(localPosition), parent.rotation);

                if (player == null)
                {
                    benchIds.Add(id);
                    continue;
                }

                player.transform.SetParent(parent, true);
                AttachBasicAI(player);
                spawned.Add(player);
                activeById.Add(id, player);
            }
        }

        public bool ContainsOnField(string id) =>
            !string.IsNullOrEmpty(id) && activeById.ContainsKey(id);

        public bool ContainsOnBench(string id) =>
            !string.IsNullOrEmpty(id) && benchIds.Contains(id);

        public bool SwapFieldAndBench(string outgoingId, string incomingId)
        {
            if (!ContainsOnField(outgoingId) || !ContainsOnBench(incomingId) ||
                team == null || team.roster == null) return false;

            AthleteProfile incoming = null;
            foreach (var profile in team.roster)
            {
                if (profile != null && GetId(profile) == incomingId)
                {
                    incoming = profile;
                    break;
                }
            }
            if (incoming == null) return false;

            GameObject outgoing = activeById[outgoingId];
            if (outgoing == null) return false;

            Vector3 position = outgoing.transform.position;
            Quaternion rotation = outgoing.transform.rotation;
            Transform parent = playerRoot != null ? playerRoot : transform;
            GameObject replacement = AthleteProfileSpawner.Spawn(incoming, position, rotation);
            if (replacement == null) return false;

            replacement.transform.SetParent(parent, true);
            spawned.Remove(outgoing);
            Destroy(outgoing);
            spawned.Add(replacement);
            activeById.Remove(outgoingId);
            activeById[incomingId] = replacement;
            benchIds.Remove(incomingId);
            benchIds.Add(outgoingId);
            return true;
        }

        private static string GetId(AthleteProfile profile) =>
            string.IsNullOrWhiteSpace(profile.athleteId) ? profile.name : profile.athleteId;
    }
}