using UnityEngine;
using UnityEngine.EventSystems;

namespace Strikora.Input
{
    /// <summary>Short-lived action input for shoot/pass/jump UI buttons.</summary>
    public sealed class TouchActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool IsHeld { get; private set; }
        public bool WasPressed { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsHeld = true;
            WasPressed = true;
        }

        public void OnPointerUp(PointerEventData eventData) => IsHeld = false;

        public bool ConsumePress()
        {
            bool value = WasPressed;
            WasPressed = false;
            return value;
        }
    }
}