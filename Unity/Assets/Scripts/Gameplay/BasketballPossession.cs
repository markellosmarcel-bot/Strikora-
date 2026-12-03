using System;
using UnityEngine;
namespace Strikora.Gameplay
{
    /// <summary>Tracks team possession. Same-team offensive rebounds reset to 14; defensive rebounds start 24.</summary>
    [RequireComponent(typeof(BasketballShotClock))]
    public sealed class BasketballPossession : MonoBehaviour
    {
        private BasketballShotClock shotClock;
        public MatchSide PossessingTeam { get; private set; }
        public bool HasPossession { get; private set; }
        public event Action<MatchSide> OnPossessionChanged;
        public event Action OnShotClockViolation;
        public event Action<MatchSide> OnOffensiveRebound;
        public event Action<MatchSide> OnDefensiveRebound;
        private void Awake() { shotClock = GetComponent<BasketballShotClock>(); shotClock.OnViolation += HandleViolation; }
        private void OnDestroy() { if (shotClock != null) shotClock.OnViolation -= HandleViolation; }
        public void Begin(MatchSide team)
        {
            PossessingTeam = team; HasPossession = true;
            shotClock.StartPossession(); OnPossessionChanged?.Invoke(team);
        }
        public bool OffensiveRebound(MatchSide team)
        {
            if (!HasPossession || PossessingTeam != team) return false;
            shotClock.OffensiveRebound(); OnOffensiveRebound?.Invoke(team); return true;
        }
        public void DefensiveRebound(MatchSide team)
        {
            if (HasPossession && PossessingTeam == team) return;
            OnDefensiveRebound?.Invoke(team);
            Begin(team);
        }
        public void Turnover()
        {
            if (HasPossession) Begin(PossessingTeam == MatchSide.Home ? MatchSide.Away : MatchSide.Home);
        }
        public void EndPeriod() { HasPossession = false; shotClock.Pause(); }
        private void HandleViolation() { if (!HasPossession) return; OnShotClockViolation?.Invoke(); Turnover(); }
    }
}