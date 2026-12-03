using System;
using System.Collections.Generic;
using UnityEngine;
namespace Strikora.Teams
{
    [Serializable] public class SubstitutionRecord
    {
        public string outgoingPlayerId, incomingPlayerId;
        public float matchMinute;
        public int windowNumber;
    }
    /// <summary>Enforces five changes across three windows; half-time does not consume a window.</summary>
    public sealed class SubstitutionManager : MonoBehaviour
    {
        [SerializeField, Min(0)] private int maximumSubstitutions = 5;
        [SerializeField, Min(1)] private int maximumWindows = 3;
        private readonly List<SubstitutionRecord> history = new List<SubstitutionRecord>();
        private readonly HashSet<string> substitutedOut = new HashSet<string>();
        private int windowsUsed, activeWindow;
        public IReadOnlyList<SubstitutionRecord> History => history;
        public int WindowsUsed => windowsUsed;
        public int SubstitutionsUsed => history.Count;
        public bool OpenSubstitutionWindow(bool halfTime = false)
        {
            if (activeWindow != 0) return false;
            if (!halfTime)
            {
                if (windowsUsed >= maximumWindows) return false;
                windowsUsed++;
            }
            activeWindow = halfTime ? -1 : windowsUsed;
            return true;
        }
        public void CloseSubstitutionWindow() { activeWindow = 0; }
        public bool TrySubstitute(TeamLineup lineup, string outgoingId, string incomingId, float minute, out string error)
        {
            error = null;
            if (lineup == null) { error = "Lineup missing."; return false; }
            if (string.IsNullOrWhiteSpace(outgoingId) || string.IsNullOrWhiteSpace(incomingId) || outgoingId == incomingId)
            { error = "Invalid selection."; return false; }
            if (history.Count >= maximumSubstitutions) { error = "Substitution limit reached."; return false; }
            if (substitutedOut.Contains(outgoingId)) { error = "Player already left."; return false; }
            if (!lineup.ContainsOnField(outgoingId) || !lineup.ContainsOnBench(incomingId))
            { error = "Choose an active player and a bench player."; return false; }
            bool openedHere = activeWindow == 0;
            if (openedHere && !OpenSubstitutionWindow()) { error = "No substitution windows remaining."; return false; }
            if (!lineup.SwapFieldAndBench(outgoingId, incomingId))
            {
                if (openedHere) CloseSubstitutionWindow();
                error = "Lineup rejected substitution."; return false;
            }
            history.Add(new SubstitutionRecord { outgoingPlayerId = outgoingId, incomingPlayerId = incomingId,
                matchMinute = Mathf.Max(0, minute), windowNumber = activeWindow });
            substitutedOut.Add(outgoingId);
            return true;
        }
        public void ResetMatch() { history.Clear(); substitutedOut.Clear(); windowsUsed = 0; activeWindow = 0; }
    }
}