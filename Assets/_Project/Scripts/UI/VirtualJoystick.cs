using BoomBa.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BoomBa.UI
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("References")]
        public RectTransform background;
        public RectTransform handle;
        public PlayerController targetPlayer;
        public float handleRange = 48f;

        private Vector2 _inputVector;
        public Vector2 Direction => _inputVector;

        private void Awake()
        {
            if (background == null) background = GetComponent<RectTransform>();
            if (targetPlayer == null) targetPlayer = FindFirstObjectByType<PlayerController>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPoint, handleRange);
                _inputVector = clamped / Mathf.Max(1f, handleRange);
                if (handle != null) handle.anchoredPosition = clamped;
                if (targetPlayer != null) targetPlayer.ExternalMoveInput = _inputVector;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _inputVector = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (targetPlayer != null) targetPlayer.ExternalMoveInput = Vector2.zero;
        }
    }
}
