using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SnowGlobe
{
    /// <summary>
    /// Cinematic orbit camera for the snow globe. Drag to rotate, scroll or pinch to zoom.
    /// Designed for mouse and touch, with damped motion suitable for WebGL.
    /// </summary>
    public class SnowGlobeOrbitCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] float distance = 8.35f;
        [SerializeField] float minDistance = 6.1f;
        [SerializeField] float maxDistance = 10.6f;
        [SerializeField] float yaw = 16f;
        [SerializeField] float pitch = 7.5f;
        [SerializeField] float minPitch = -4f;
        [SerializeField] float maxPitch = 34f;
        [SerializeField] float rotateSensitivity = 0.18f;
        [SerializeField] float zoomSensitivity = 0.85f;
        [SerializeField] float damping = 10f;
        [SerializeField] float idleSwayDegrees = 4.5f;
        [SerializeField] float idleSwaySpeed = 0.12f;
        [SerializeField] Vector3 targetOffset = new Vector3(0f, 2.12f, 0f);

        float _yaw;
        float _pitch;
        float _distance;
        float _targetYaw;
        float _targetPitch;
        float _targetDistance;
        bool _dragging;
        Vector2 _lastPointer;
        float _idleTime;
        int _activeTouchId = -1;
        bool _controlsActive = true;

        public bool ControlsActive
        {
            get { return _controlsActive; }
            set { _controlsActive = value; }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void RestoreDefaultView()
        {
            _yaw = _targetYaw = yaw;
            _pitch = _targetPitch = pitch;
            _distance = _targetDistance = distance;
            _dragging = false;
            _idleTime = 0f;
            ApplyOrbitPose();
        }

        void ApplyOrbitPose()
        {
            Vector3 focus = (target != null ? target.position : Vector3.zero) + targetOffset;
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.position = focus + rotation * (Vector3.back * _distance);
            transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
        }

        void Awake()
        {
            _yaw = _targetYaw = yaw;
            _pitch = _targetPitch = pitch;
            _distance = _targetDistance = distance;
        }

        void LateUpdate()
        {
            if (!_controlsActive)
                return;

            HandlePointer();
            HandleZoom();

            if (!_dragging)
            {
                _idleTime += Time.deltaTime;
                float sway = Mathf.Sin(_idleTime * idleSwaySpeed * Mathf.PI * 2f) * idleSwayDegrees;
                _targetYaw += sway * Time.deltaTime * 0.15f;
            }

            float t = 1f - Mathf.Exp(-damping * Time.deltaTime);
            _yaw = Mathf.Lerp(_yaw, _targetYaw, t);
            _pitch = Mathf.Lerp(_pitch, _targetPitch, t);
            _distance = Mathf.Lerp(_distance, _targetDistance, t);

            Vector3 focus = (target != null ? target.position : Vector3.zero) + targetOffset;
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.position = focus + rotation * (Vector3.back * _distance);
            transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
        }

        void HandlePointer()
        {
            if (TryGetTouch(out Vector2 touchPos, out bool touchDown, out bool touchHeld, out bool touchUp))
            {
                if (touchDown)
                {
                    _dragging = true;
                    _lastPointer = touchPos;
                }
                else if (touchHeld && _dragging)
                {
                    ApplyDrag(touchPos);
                }
                else if (touchUp)
                {
                    _dragging = false;
                    _activeTouchId = -1;
                }
                return;
            }

            if (TryGetMouse(out Vector2 mousePos, out bool mouseDown, out bool mouseHeld, out bool mouseUp))
            {
                if (mouseDown)
                {
                    _dragging = true;
                    _lastPointer = mousePos;
                }
                else if (mouseHeld && _dragging)
                {
                    ApplyDrag(mousePos);
                }
                else if (mouseUp)
                {
                    _dragging = false;
                }
            }
        }

        void ApplyDrag(Vector2 pointer)
        {
            Vector2 delta = pointer - _lastPointer;
            _lastPointer = pointer;
            _targetYaw += delta.x * rotateSensitivity;
            _targetPitch -= delta.y * rotateSensitivity;
            _targetPitch = Mathf.Clamp(_targetPitch, minPitch, maxPitch);
        }

        void HandleZoom()
        {
            float zoomDelta = 0f;

#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
                zoomDelta += Mouse.current.scroll.ReadValue().y * 0.01f;

            if (Touchscreen.current != null && Touchscreen.current.touches.Count >= 2)
            {
                var t0 = Touchscreen.current.touches[0];
                var t1 = Touchscreen.current.touches[1];
                if (t0.press.isPressed && t1.press.isPressed)
                {
                    Vector2 p0 = t0.position.ReadValue();
                    Vector2 p1 = t1.position.ReadValue();
                    Vector2 d0 = t0.delta.ReadValue();
                    Vector2 d1 = t1.delta.ReadValue();
                    float prev = Vector2.Distance(p0 - d0, p1 - d1);
                    float current = Vector2.Distance(p0, p1);
                    zoomDelta += (current - prev) * 0.02f;
                    _dragging = false;
                }
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            if (Mathf.Abs(zoomDelta) < 0.0001f)
            {
                zoomDelta += Input.mouseScrollDelta.y;
                if (Input.touchCount == 2)
                {
                    UnityEngine.Touch a = Input.GetTouch(0);
                    UnityEngine.Touch b = Input.GetTouch(1);
                    Vector2 prevA = a.position - a.deltaPosition;
                    Vector2 prevB = b.position - b.deltaPosition;
                    float prev = Vector2.Distance(prevA, prevB);
                    float current = Vector2.Distance(a.position, b.position);
                    zoomDelta += (current - prev) * 0.02f;
                    _dragging = false;
                }
            }
#endif

            if (Mathf.Abs(zoomDelta) > 0.0001f)
                _targetDistance = Mathf.Clamp(_targetDistance - zoomDelta * zoomSensitivity, minDistance, maxDistance);
        }

        bool TryGetMouse(out Vector2 pos, out bool down, out bool held, out bool up)
        {
            pos = default;
            down = held = up = false;

#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                pos = Mouse.current.position.ReadValue();
                down = Mouse.current.leftButton.wasPressedThisFrame;
                held = Mouse.current.leftButton.isPressed;
                up = Mouse.current.leftButton.wasReleasedThisFrame;
                return down || held || up;
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            pos = Input.mousePosition;
            down = Input.GetMouseButtonDown(0);
            held = Input.GetMouseButton(0);
            up = Input.GetMouseButtonUp(0);
            return down || held || up || Input.mousePresent;
#else
            return false;
#endif
        }

        bool TryGetTouch(out Vector2 pos, out bool down, out bool held, out bool up)
        {
            pos = default;
            down = held = up = false;

#if ENABLE_INPUT_SYSTEM
            if (Touchscreen.current != null)
            {
                var touches = Touchscreen.current.touches;
                for (int i = 0; i < touches.Count; i++)
                {
                    var touch = touches[i];
                    if (!touch.press.isPressed && !touch.press.wasReleasedThisFrame)
                        continue;
                    if (_activeTouchId >= 0 && touch.touchId.ReadValue() != _activeTouchId && !touch.press.wasPressedThisFrame)
                        continue;

                    pos = touch.position.ReadValue();
                    down = touch.press.wasPressedThisFrame;
                    held = touch.press.isPressed;
                    up = touch.press.wasReleasedThisFrame;
                    if (down)
                        _activeTouchId = touch.touchId.ReadValue();
                    return true;
                }
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount == 1)
            {
                UnityEngine.Touch touch = Input.GetTouch(0);
                pos = touch.position;
                down = touch.phase == UnityEngine.TouchPhase.Began;
                held = touch.phase == UnityEngine.TouchPhase.Moved || touch.phase == UnityEngine.TouchPhase.Stationary;
                up = touch.phase == UnityEngine.TouchPhase.Ended || touch.phase == UnityEngine.TouchPhase.Canceled;
                return true;
            }
#endif
            return false;
        }
    }
}
