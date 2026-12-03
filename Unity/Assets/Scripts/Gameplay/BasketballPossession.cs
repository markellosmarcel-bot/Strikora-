using System;
using UnityEngine;
namespace Strikora.Gameplay
{
    /// <summary>Coordinates possession ownership and the 24/14-second shot clock.</summary>
    [RequireComponent(typeof(BasketballShotClock))]
    public sealed class BasketballPossession : MonoBehaviour
    {
        private BasketballShotClock shotClock;
        public MatchSide PossessingTeam { get; private set; }
        public bool HasPossession { get; private set; }
        public event Action<MatchSide> OnPossessionChanged;
        public event Action OnShotClockViolation;
        private void Awake() { shotClock=GetComponent<BasketballShotClock>(); shotClock.OnViolation+=HandleViolation; }
        private void OnDestroy() { if(shotClock!=null)shotClock.OnViolation-=HandleViolation; }
        public void Begin(MatchSide team) { PossessingTeam=team; HasPossession=true; shotClock.StartPossession(); OnPossessionChanged?.Invoke(team); }
        public void OffensiveRebound(MatchSide team) { if(!HasPossession||PossessingTeam!=team){Begin(team);return;} shotClock.OffensiveRebound(); }
        public void Turnover() { if(HasPossession)Begin(PossessingTeam==MatchSide.Home?MatchSide.Away:MatchSide.Home); }
        public void EndPeriod() { HasPossession=false; shotClock.Pause(); }
        private void HandleViolation() { if(!HasPossession)return; OnShotClockViolation?.Invoke(); Turnover(); }
    }
}