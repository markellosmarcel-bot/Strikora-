using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>Drives common humanoid animation parameters from movement and ball actions.</summary>
    public sealed class AthleteAnimatorDriver : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string speedName = "Move";
        [SerializeField] private string sprintName = "Sprint";
        [SerializeField] private string jumpName = "Jump";
        [SerializeField] private string actionName = "Action";
        private int speedHash, sprintHash, jumpHash, actionHash;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            speedHash = Animator.StringToHash(speedName);
            sprintHash = Animator.StringToHash(sprintName);
            jumpHash = Animator.StringToHash(jumpName);
            actionHash = Animator.StringToHash(actionName);
        }

        public void SetLocomotion(float normalizedSpeed, bool sprinting)
        {
            if (animator == null) return;
            animator.SetFloat(speedHash, Mathf.Clamp01(normalizedSpeed), 0.12f, Time.deltaTime);
            animator.SetBool(sprintHash, sprinting);
        }

        public void TriggerJump() { if (animator != null) animator.SetTrigger(jumpHash); }
        public void TriggerAction(int action) { if (animator != null) animator.SetInteger(actionHash, action); }
    }
}