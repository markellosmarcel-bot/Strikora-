using System; using UnityEngine;
namespace Strikora.Gameplay {
 public sealed class BasketballShotClock:MonoBehaviour {
  [SerializeField,Min(1f)] float shotDuration=24f; [SerializeField,Min(1f)] float offensiveReboundDuration=14f;
  public float Remaining{get;private set;} public bool IsRunning{get;private set;} public event Action OnViolation;
  void Awake(){ResetClock();}
  void Update(){if(!IsRunning)return;Remaining=Mathf.Max(0f,Remaining-Time.deltaTime);if(Remaining<=0f){IsRunning=false;OnViolation?.Invoke();}}
  public void StartPossession(){Remaining=shotDuration;IsRunning=true;}
  public void OffensiveRebound(){Remaining=Mathf.Min(Remaining,offensiveReboundDuration);IsRunning=true;}
  public void Pause(){IsRunning=false;}
  public void ResetClock(){Remaining=shotDuration;IsRunning=false;}
  public void SetRemaining(float seconds){Remaining=Mathf.Clamp(seconds,0f,shotDuration);}
 }
}