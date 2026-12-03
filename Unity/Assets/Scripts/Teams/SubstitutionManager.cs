using System.Collections.Generic;
using UnityEngine;
using Strikora.Gameplay;

namespace Strikora.Teams {
    // Match-side roster state. Wire this to the match UI and referee/rule settings.
    public sealed class SubstitutionManager : MonoBehaviour {
        [SerializeField, Min(0)] private int maximumSubstitutions = 5;
        [SerializeField] private bool allowReturnSubstitutions;
        private readonly HashSet<int> substitutedOut = new HashSet<int>();
        private readonly HashSet<int> substitutedIn = new HashSet<int>();
        public int UsedSubstitutions => substitutedOut.Count;
        public int RemainingSubstitutions => Mathf.Max(0, maximumSubstitutions - UsedSubstitutions);

        public bool TrySubstitute(TeamDefinition team, int outgoingIndex, int incomingIndex, out string reason) {
            reason = string.Empty;
            if (team == null || team.roster == null) { reason = "Team roster is unavailable."; return false; }
            if (outgoingIndex < 0 || incomingIndex < 0 || outgoingIndex >= team.roster.Length || incomingIndex >= team.roster.Length) { reason = "Roster index is out of range."; return false; }
            if (outgoingIndex == incomingIndex) { reason = "Choose two different players."; return false; }
            if (team.roster[outgoingIndex] == null || team.roster[incomingIndex] == null) { reason = "Both player profiles must exist."; return false; }
            if (substitutedOut.Contains(outgoingIndex) || substitutedIn.Contains(incomingIndex)) { reason = "This player has already been involved in a substitution."; return false; }
            if (!allowReturnSubstitutions && substitutedOut.Contains(incomingIndex)) { reason = "A substituted-out player cannot return."; return false; }
            if (RemainingSubstitutions <= 0) { reason = "No substitutions remain."; return false; }
            substitutedOut.Add(outgoingIndex);
            substitutedIn.Add(incomingIndex);
            return true;
        }
        public void ResetForMatch() { substitutedOut.Clear(); substitutedIn.Clear(); }
        public void ConfigureRules(int maximum, bool returnAllowed) { maximumSubstitutions = Mathf.Max(0, maximum); allowReturnSubstitutions = returnAllowed; }
    }
}