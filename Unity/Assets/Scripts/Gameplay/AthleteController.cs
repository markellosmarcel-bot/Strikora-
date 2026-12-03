using UnityEngine;

namespace Strikora.Gameplay
{
    /// <summary>Animator-ready human athlete controller. Add a Humanoid Avatar and map the parameters.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class AthleteController : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private float moveSpeed = 5.2f;
        [SerializeField] private float sprintMultiplier = 1.45f;
        [SerializeField] private float turnSpeed = 540f;
        [SerializeField] private string moveParameter = "Move";
        [SerializeField] private string sprintParameter = "Sprint";

        private CharacterController character;

        private void Awake()
        {
            character = GetComponent<CharacterController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        public void Move(Vector2 input, bool sprint)
        {
            Vector3 direction = new Vector3(input.x, 0f, input.y);
            direction = Vector3.ClampMagnitude(direction, 1f);
            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            float speed = moveSpeed * (sprint ? sprintMultiplier : 1f);
            character.SimpleMove(direction * speed);

            if (animator != null)
            {
                animator.SetFloat(moveParameter, direction.magnitude * (sprint ? sprintMultiplier : 1f), 0.12f, Time.deltaTime);
                animator.SetBool(sprintParameter, sprint && direction.sqrMagnitude > 0.01f);
            }
        }
    }
}