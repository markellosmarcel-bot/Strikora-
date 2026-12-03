using UnityEngine;
using Strikora.Input;

namespace Strikora.Gameplay
{
    /// <summary>Connects virtual mobile controls or keyboard input to an athlete.</summary>
    public sealed class AthleteInputBridge : MonoBehaviour
    {
        [SerializeField] private AthleteController athlete;
        [SerializeField] private VirtualJoystick joystick;
        [SerializeField] private TouchActionButton sprintButton;
        [SerializeField] private bool allowKeyboard = true;

        private void Awake()
        {
            if (athlete == null) athlete = GetComponent<AthleteController>();
        }

        private void Update()
        {
            Vector2 move = joystick != null ? joystick.Value : Vector2.zero;
            bool sprint = sprintButton != null && sprintButton.IsHeld;

            if (allowKeyboard)
            {
                Vector2 keyboard = new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"),
                    UnityEngine.Input.GetAxisRaw("Vertical"));
                if (keyboard.sqrMagnitude > move.sqrMagnitude) move = keyboard;
                sprint |= UnityEngine.Input.GetKey(KeyCode.LeftShift);
            }

            if (athlete != null) athlete.Move(move, sprint);
        }
    }
}