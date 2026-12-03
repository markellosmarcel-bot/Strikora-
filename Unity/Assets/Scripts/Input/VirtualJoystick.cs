using UnityEngine;
using UnityEngine.EventSystems;

namespace Strikora.Input
{
    /// <summary>Attach to a UI joystick background. Configure a RectTransform handle.</summary>
    public sealed class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField, Range(20f, 200f)] private float radius = 80f;
        public Vector2 Value { get; private set; }

        public void ConfigureHandle(RectTransform targetHandle) { handle = targetHandle; }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            RectTransform rect = transform as RectTransform;
            if (rect == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position,
                eventData.pressEventCamera, out Vector2 local)) return;

            Vector2 normalized = Vector2.ClampMagnitude(local / Mathf.Max(radius, 1f), 1f);
            Value = normalized;
            if (handle != null) handle.anchoredPosition = normalized * radius;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }
}