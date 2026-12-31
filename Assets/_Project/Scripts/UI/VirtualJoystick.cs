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
        private Vector2 _defaultBgPos;
        private int _controlMode = 1;
        public Vector2 Direction => _inputVector;

        private void Awake()
        {
            if (background == null) background = GetComponent<RectTransform>();
            if (targetPlayer == null) targetPlayer = FindFirstObjectByType<PlayerController>();
            if (background != null) _defaultBgPos = background.anchoredPosition;
            RefreshControlMode();
        }

        private void OnEnable()
        {
            RefreshControlMode();
        }

        public void RefreshControlMode()
        {
            _controlMode = Mathf.Clamp(PlayerPrefs.GetInt("JoyStick3", 1), 0, 3);
            if (background != null && _controlMode != 1)
                background.anchoredPosition = _defaultBgPos;
            ResetInput();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_controlMode == 1) MoveBackgroundToPointer(eventData);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPoint, handleRange);
                Vector2 direction = clamped / Mathf.Max(1f, handleRange);
                if (_controlMode == 0 && direction.sqrMagnitude > 0.0001f)
                    direction = Mathf.Abs(direction.x) > Mathf.Abs(direction.y)
                        ? new Vector2(Mathf.Sign(direction.x), 0f)
                        : new Vector2(0f, Mathf.Sign(direction.y));
                float deadzone = _controlMode == 3 ? 0.08f : 0.12f;
                _inputVector = direction.magnitude < deadzone ? Vector2.zero : direction;
                if (handle != null) handle.anchoredPosition = clamped;
                if (targetPlayer != null) targetPlayer.ExternalMoveInput = _inputVector;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetInput();
            if (_controlMode == 1 && background != null)
                background.anchoredPosition = _defaultBgPos;
        }

        private void MoveBackgroundToPointer(PointerEventData eventData)
        {
            if (background == null || background.parent == null) return;
            RectTransform parent = background.parent as RectTransform;
            if (parent == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position, eventData.pressEventCamera, out Vector2 localPoint)) return;

            Vector3[] corners = new Vector3[4];
            parent.GetLocalCorners(corners);
            float leftEdge = Mathf.Lerp(corners[0].x, corners[3].x, 0.5f);
            float xMin = Mathf.Min(corners[0].x, corners[3].x);
            float xMax = Mathf.Min(leftEdge, Mathf.Max(corners[1].x, corners[2].x));
            localPoint.x = Mathf.Clamp(localPoint.x, xMin, xMax);
            background.anchoredPosition = localPoint;
        }

        private void ResetInput()
        {
            _inputVector = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (targetPlayer != null) targetPlayer.ExternalMoveInput = Vector2.zero;
        }
    }
}
