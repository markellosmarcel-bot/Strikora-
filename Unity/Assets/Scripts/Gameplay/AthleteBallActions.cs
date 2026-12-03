using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>
    /// Ball actions callable by keyboard controls or mobile UI buttons.
    /// Attach to a human athlete prefab; the profile spawner adds it automatically.
    /// </summary>
    public sealed class AthleteBallActions : MonoBehaviour
    {
        [Header("Ball interaction")]
        [SerializeField] private float interactionRadius = 2.2f;
        [SerializeField] private float actionCooldown = 0.28f;
        [SerializeField] private LayerMask ballLayers = ~0;
        [SerializeField] private bool basketballMode;
        [SerializeField] private float passElevation = 0.06f;
        [SerializeField] private float shotElevation = 0.34f;
        [SerializeField] private string passTrigger = "Pass";
        [SerializeField] private string shotTrigger = "Shoot";

        private float nextActionTime;
        private Animator athleteAnimator;
        private bool keyboardInputEnabled;

        private void Awake()
        {
            athleteAnimator = GetComponentInChildren<Animator>(true);
        }

        private void Update()
        {
            // Only the HUD-bound athlete reads keyboard input; all other athletes may be AI-controlled.
            if (!keyboardInputEnabled) return;
            if (Input.GetKeyDown(KeyCode.E)) Pass();
            if (Input.GetKeyDown(KeyCode.F)) Shoot();
            if (Input.GetKeyDown(KeyCode.Q)) SetBasketballMode(!basketballMode);
        }

        public void SetKeyboardInputEnabled(bool enabled) { keyboardInputEnabled = enabled; }

        public void SetBasketballMode(bool enabled)
        {
            basketballMode = enabled;
        }

        public void Pass()
        {
            PlayBall(passElevation, passTrigger);
        }

        public void Shoot()
        {
            PlayBall(shotElevation, shotTrigger);
        }

        private void PlayBall(float elevation, string animationTrigger)
        {
            if (Time.time < nextActionTime) return;

            SportsBall ball = FindNearbyBall();
            if (ball == null) return;

            Vector3 direction = transform.forward + Vector3.up * elevation;
            ball.Kick(direction, basketballMode);
            nextActionTime = Time.time + Mathf.Max(0.05f, actionCooldown);

            if (athleteAnimator != null && !string.IsNullOrEmpty(animationTrigger))
            {
                int triggerHash = Animator.StringToHash(animationTrigger);
                if (HasTrigger(athleteAnimator, triggerHash))
                    athleteAnimator.SetTrigger(triggerHash);
            }
        }

        private SportsBall FindNearbyBall()
        {
            Collider[] nearby = Physics.OverlapSphere(
                transform.position, interactionRadius, ballLayers, QueryTriggerInteraction.Ignore);

            SportsBall best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < nearby.Length; i++)
            {
                SportsBall candidate = nearby[i].GetComponentInParent<SportsBall>();
                if (candidate == null) candidate = nearby[i].GetComponentInChildren<SportsBall>();
                if (candidate == null) continue;

                float distance = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    best = candidate;
                    bestDistance = distance;
                }
            }
            return best;
        }

        private static bool HasTrigger(Animator animator, int hash)
        {
            foreach (AnimatorControllerParameter parameter in animator.parameters)
                if (parameter.nameHash == hash &&
                    parameter.type == AnimatorControllerParameterType.Trigger)
                    return true;
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}
