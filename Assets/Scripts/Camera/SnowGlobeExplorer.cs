using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SnowGlobe
{
    /// <summary>
    /// Press Enter to dissolve through the glass and walk the miniature town.
    /// Orbit remains the default view. Enter again returns to the globe.
    /// </summary>
    public class SnowGlobeExplorer : MonoBehaviour
    {
        enum Mode
        {
            Orbit,
            Entering,
            Walk,
            Leaving
        }

        [SerializeField] float globeRadius = 2.0f;
        [SerializeField] float walkRadius = 1.72f;
        [SerializeField] float eyeHeight = 0.176f;
        [SerializeField] float walkSpeed = 0.34f;
        [SerializeField] float runMultiplier = 1.85f;
        [SerializeField] float lookSensitivity = 0.12f;
        [SerializeField] float walkFov = 62f;
        [SerializeField] float walkNearClip = 0.012f;
        [SerializeField] float transitionSeconds = 2.35f;
        [SerializeField] float bodyRadius = 0.042f;

        Camera _camera;
        SnowGlobeOrbitCamera _orbit;
        Transform _glass;
        Transform _snow;
        Mode _mode = Mode.Orbit;
        float _orbitFov;
        float _orbitNear;
        Vector3 _orbitPos;
        Quaternion _orbitRot;
        Vector3 _walkPos;
        float _yaw;
        float _pitch;
        float _transition;
        Vector3 _fromPos;
        Quaternion _fromRot;
        Vector3 _toPos;
        Quaternion _toRot;
        bool _mouseLook = true;
        float _hintPulse;
        float _walkHintUntil;
        Texture2D _fadeTex;
        readonly List<Renderer> _glassRenderers = new List<Renderer>();
        readonly List<Material> _glassMaterials = new List<Material>();
        readonly List<GlassState> _glassRest = new List<GlassState>();
        readonly List<Bounds> _blockers = new List<Bounds>();

        struct GlassState
        {
            public float baseAlpha;
            public float rimAlpha;
            public float fresnel;
            public float reflection;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindFirstObjectByType<SnowGlobeExplorer>() != null)
                return;

            Camera cam = Camera.main;
            if (cam == null)
                return;

            cam.gameObject.AddComponent<SnowGlobeExplorer>();
        }

        void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_camera == null)
                _camera = Camera.main;
            _orbit = GetComponent<SnowGlobeOrbitCamera>();
            _orbitFov = _camera != null ? _camera.fieldOfView : 30f;
            _orbitNear = _camera != null ? _camera.nearClipPlane : 0.1f;
            CacheScene();
            BuildFadeTexture();
        }

        void OnDestroy()
        {
            RestoreGlass(1f);
            UnlockMouse();
            if (_fadeTex != null)
                Destroy(_fadeTex);
        }

        void Update()
        {
            if (_camera == null)
                return;

            _hintPulse += Time.deltaTime;

            if (_mode == Mode.Orbit)
            {
                if (WantsToggle())
                    BeginEnter();
                return;
            }

            if (_mode == Mode.Walk)
            {
                if (WasdPressed())
                    _walkHintUntil = Time.time + 3.2f;
                HandleWalkLook();
                HandleWalkMove();
                if (WantsToggle())
                    BeginLeave();
                return;
            }

            TickTransition();
        }

        void LateUpdate()
        {
            if (_mode == Mode.Walk)
                ApplyWalkPose();
        }

        void OnGUI()
        {
            if (_camera == null)
                return;

            float fade = CurrentFade();
            if (fade > 0.001f && _fadeTex != null)
            {
                Color prev = GUI.color;
                GUI.color = new Color(0.86f, 0.92f, 0.98f, fade);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _fadeTex, ScaleMode.StretchToFill);
                GUI.color = prev;
            }

            DrawHint();
        }

        void CacheScene()
        {
            GameObject glass = GameObject.Find("Glass");
            if (glass != null)
                _glass = glass.transform;

            GameObject snow = GameObject.Find("Snow Terrain");
            if (snow != null)
                _snow = snow.transform;

            _glassRenderers.Clear();
            CacheGlassRenderer("Glass Outer");
            CacheGlassRenderer("Glass Inner");
        }

        void CacheGlassRenderer(string name)
        {
            GameObject go = GameObject.Find(name);
            if (go == null)
                return;
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                _glassRenderers.Add(renderer);
        }

        void BeginEnter()
        {
            CacheScene();
            CaptureGlass();
            CaptureBlockers();

            _orbitPos = transform.position;
            _orbitRot = transform.rotation;
            if (_orbit != null)
                _orbit.ControlsActive = false;

            _walkPos = FindSpawn();
            Vector3 look = FindLookTarget(_walkPos);
            Vector3 flat = look - _walkPos;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f)
                flat = Vector3.forward;
            _yaw = Quaternion.LookRotation(flat.normalized, Vector3.up).eulerAngles.y;
            _pitch = -8f;

            _fromPos = _orbitPos;
            _fromRot = _orbitRot;
            _toPos = _walkPos;
            _toRot = Quaternion.Euler(_pitch, _yaw, 0f);
            _transition = 0f;
            _mode = Mode.Entering;
            _camera.nearClipPlane = walkNearClip;
        }

        void BeginLeave()
        {
            UnlockMouse();
            _fromPos = transform.position;
            _fromRot = transform.rotation;
            _toPos = _orbitPos;
            _toRot = _orbitRot;
            _transition = 0f;
            _mode = Mode.Leaving;
        }

        void TickTransition()
        {
            _transition += Time.deltaTime / Mathf.Max(0.2f, transitionSeconds);
            float t = Mathf.Clamp01(_transition);
            float eased = t * t * (3f - 2f * t);

            Vector3 glassCenter = GlobeCenter();
            Vector3 through = Vector3.Lerp(_fromPos, _toPos, eased);
            if (_mode == Mode.Entering)
            {
                Vector3 outside = glassCenter + (_fromPos - glassCenter).normalized * (globeRadius + 0.18f);
                Vector3 inside = glassCenter + (_toPos - glassCenter).normalized * (globeRadius - 0.22f);
                if (t < 0.42f)
                    through = Vector3.Lerp(_fromPos, outside, Smooth(t / 0.42f));
                else if (t < 0.62f)
                    through = Vector3.Lerp(outside, inside, Smooth((t - 0.42f) / 0.20f));
                else
                    through = Vector3.Lerp(inside, _toPos, Smooth((t - 0.62f) / 0.38f));
            }
            else
            {
                Vector3 inside = glassCenter + (_fromPos - glassCenter).normalized * (globeRadius - 0.22f);
                Vector3 outside = glassCenter + (_toPos - glassCenter).normalized * (globeRadius + 0.18f);
                if (t < 0.38f)
                    through = Vector3.Lerp(_fromPos, inside, Smooth(t / 0.38f));
                else if (t < 0.58f)
                    through = Vector3.Lerp(inside, outside, Smooth((t - 0.38f) / 0.20f));
                else
                    through = Vector3.Lerp(outside, _toPos, Smooth((t - 0.58f) / 0.42f));
            }

            transform.position = through;
            transform.rotation = Quaternion.Slerp(_fromRot, _toRot, eased);

            float glassFade = _mode == Mode.Entering ? Mathf.Clamp01((t - 0.28f) / 0.34f) : 1f - Mathf.Clamp01((t - 0.38f) / 0.34f);
            ApplyGlass(1f - glassFade);

            float fovT = _mode == Mode.Entering ? eased : 1f - eased;
            _camera.fieldOfView = Mathf.Lerp(_orbitFov, walkFov, fovT);

            if (t < 1f)
                return;

            if (_mode == Mode.Entering)
            {
                _mode = Mode.Walk;
                ApplyGlass(0f);
                _camera.fieldOfView = walkFov;
                _camera.nearClipPlane = walkNearClip;
                ApplyWalkPose();
                LockMouse();
                _walkHintUntil = Time.time + 4.2f;
            }
            else
            {
                FinishOrbit();
            }
        }

        void FinishOrbit()
        {
            RestoreGlass(1f);
            _camera.fieldOfView = _orbitFov;
            _camera.nearClipPlane = _orbitNear;
            transform.position = _orbitPos;
            transform.rotation = _orbitRot;
            if (_orbit != null)
            {
                _orbit.ControlsActive = true;
                _orbit.RestoreDefaultView();
            }
            _mode = Mode.Orbit;
            UnlockMouse();
        }

        void HandleWalkLook()
        {
            if (WasEscapePressed())
            {
                if (_mouseLook)
                {
                    _mouseLook = false;
                    UnlockMouse();
                }
            }

            if (WasClickPressed() && !_mouseLook)
            {
                _mouseLook = true;
                LockMouse();
            }

            Vector2 delta = ReadLookDelta();
            if (!_mouseLook && delta.sqrMagnitude < 0.0001f)
                return;

            _yaw += delta.x * lookSensitivity;
            _pitch -= delta.y * lookSensitivity;
            _pitch = Mathf.Clamp(_pitch, -72f, 72f);
        }

        void HandleWalkMove()
        {
            Vector2 input = ReadMove();
            if (input.sqrMagnitude < 0.0001f)
            {
                KeepInsideGlobe();
                SnapToSnow();
                return;
            }

            input = Vector2.ClampMagnitude(input, 1f);
            float speed = walkSpeed * (IsRunning() ? runMultiplier : 1f);
            Quaternion yawRot = Quaternion.Euler(0f, _yaw, 0f);
            Vector3 wish = yawRot * new Vector3(input.x, 0f, input.y) * speed * Time.deltaTime;
            Vector3 next = _walkPos + wish;
            next = ResolveBlockers(next);
            _walkPos = next;
            KeepInsideGlobe();
            SnapToSnow();
        }

        void ApplyWalkPose()
        {
            transform.position = _walkPos;
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        Vector3 FindSpawn()
        {
            Vector3 center = GlobeCenter();
            GameObject square = GameObject.Find("Village Square");
            if (square != null)
                center = square.transform.position;

            Vector3 best = center + new Vector3(0f, 0f, -0.66f);
            float bestScore = float.NegativeInfinity;
            var loop = GameObject.Find("Neighborhood Loop");
            var village = GameObject.Find("Village");
            float spawnRadius = loop != null ? 0.66f : 0.64f;
            if (village != null && loop != null)
                spawnRadius = 0.56f * village.transform.lossyScale.x;
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI * 2f / 16f;
                Vector3 candidate = center + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * spawnRadius;
                candidate.y = SampleSnow(candidate.x, candidate.z) + eyeHeight;
                float clearance = Clearance(candidate);
                float southBias = -candidate.z * 0.22f;
                float score = clearance + southBias;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            best.y = SampleSnow(best.x, best.z) + eyeHeight;
            return best;
        }

        float Clearance(Vector3 point)
        {
            float nearest = 2f;
            if (_blockers.Count == 0)
                return 0.4f;
            for (int i = 0; i < _blockers.Count; i++)
            {
                Vector3 closest = _blockers[i].ClosestPoint(point);
                Vector3 delta = point - closest;
                delta.y = 0f;
                nearest = Mathf.Min(nearest, delta.magnitude);
            }
            return nearest;
        }

        Vector3 FindLookTarget(Vector3 from)
        {
            GameObject tree = GameObject.Find("Communal Christmas Tree");
            if (tree == null)
                tree = GameObject.Find("Village Square");
            if (tree != null)
                return tree.transform.position + Vector3.up * 0.08f;
            return from + Vector3.forward;
        }

        void SnapToSnow()
        {
            _walkPos.y = SampleSnow(_walkPos.x, _walkPos.z) + eyeHeight;
        }

        float SampleSnow(float x, float z)
        {
            Vector3 origin = new Vector3(x, GlobeCenter().y + globeRadius + 0.4f, z);
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, globeRadius * 3f);
            float bestSnow = float.NegativeInfinity;
            float bestAny = float.NegativeInfinity;
            bool foundSnow = false;
            bool foundAny = false;
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].point.y > bestAny)
                {
                    bestAny = hits[i].point.y;
                    foundAny = true;
                }

                if (_snow != null && hits[i].collider.transform != _snow && !hits[i].collider.transform.IsChildOf(_snow))
                    continue;
                if (hits[i].point.y > bestSnow)
                {
                    bestSnow = hits[i].point.y;
                    foundSnow = true;
                }
            }

            if (foundSnow)
                return bestSnow;
            if (foundAny)
                return bestAny;
            return 1.02f;
        }

        void KeepInsideGlobe()
        {
            Vector3 center = GlobeCenter();
            Vector3 offset = _walkPos - center;
            float max = walkRadius;
            if (offset.magnitude <= max)
                return;
            _walkPos = center + offset.normalized * max;
        }

        Vector3 ResolveBlockers(Vector3 next)
        {
            Vector3 resolved = next;
            for (int i = 0; i < _blockers.Count; i++)
            {
                Bounds b = _blockers[i];
                Vector3 closest = b.ClosestPoint(resolved);
                Vector3 delta = resolved - closest;
                delta.y = 0f;
                float dist = delta.magnitude;
                if (dist >= bodyRadius)
                    continue;

                if (dist < 0.0001f)
                {
                    Vector3 away = resolved - b.center;
                    away.y = 0f;
                    if (away.sqrMagnitude < 0.0001f)
                        away = Vector3.right;
                    resolved = new Vector3(b.center.x, resolved.y, b.center.z) + away.normalized * (Mathf.Max(b.extents.x, b.extents.z) + bodyRadius);
                }
                else
                {
                    resolved += delta.normalized * (bodyRadius - dist);
                }
            }
            return resolved;
        }

        void CaptureBlockers()
        {
            _blockers.Clear();
            AddBlocker("David and Dori Retreat", 0.05f);
            AddBlocker("Robert Residence", 0.05f);
            AddBlocker("Sharon Hawaiian Residence", 0.05f);
            AddBlocker("Alan Harvey Residence", 0.05f);
            AddBlocker("John Harvey Residence", 0.05f);
            AddBlocker("Karen and Mike Ranch", 0.05f);
            AddBlocker("Denise Brooks Residence", 0.05f);
            AddBlocker("Communal Christmas Tree", 0.10f);
            AddBlocker("Sharon Palm A", 0.04f);
            AddBlocker("Sharon Palm B", 0.04f);
            AddBlocker("Sharon Tropical Tree", 0.04f);
            AddBlocker("Denise Palm A", 0.04f);
            AddBlocker("Denise Palm B", 0.04f);
            AddBlocker("Park Snowman Papa", 0.028f);
            AddBlocker("Park Snowman Mama", 0.026f);
            AddBlocker("Park Snowman Kid", 0.022f);
            AddBlocker("Park Snowman Gazebo", 0.024f);
            AddBlocker("Snowman Denise", 0.024f);
            AddBlocker("Snowman Robert", 0.024f);
            AddBlocker("Snowman David", 0.024f);
            AddBlocker("Snowman Sharon", 0.024f);
            AddBlocker("Snowman Alan", 0.024f);
            AddBlocker("Snowman John", 0.024f);
            AddBlocker("Snowman Maguire", 0.024f);
            AddBlocker("Park Gazebo", 0.06f);
            AddBlocker("Park Cane S", 0.02f);
            AddBlocker("Park Cane N", 0.02f);
            AddBlocker("Park Cane W", 0.02f);
            AddBlocker("Park Cane E", 0.02f);
        }

        void AddBlocker(string name, float pad)
        {
            GameObject go = GameObject.Find(name);
            if (go == null)
                return;

            Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers == null || renderers.Length == 0)
                return;

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            bounds.Expand(new Vector3(pad, 0f, pad));
            if (bounds.size.x < 0.04f || bounds.size.z < 0.04f)
                return;
            _blockers.Add(bounds);
        }

        Vector3 GlobeCenter()
        {
            if (_glass != null)
                return _glass.position;
            return new Vector3(0f, 2.18f, 0f);
        }

        void CaptureGlass()
        {
            RestoreGlass(1f);
            _glassMaterials.Clear();
            _glassRest.Clear();
            for (int i = 0; i < _glassRenderers.Count; i++)
            {
                Renderer renderer = _glassRenderers[i];
                if (renderer == null)
                    continue;
                Material mat = renderer.material;
                _glassMaterials.Add(mat);
                _glassRest.Add(new GlassState
                {
                    baseAlpha = mat.HasProperty("_BaseAlpha") ? mat.GetFloat("_BaseAlpha") : 0.03f,
                    rimAlpha = mat.HasProperty("_RimAlpha") ? mat.GetFloat("_RimAlpha") : 0.6f,
                    fresnel = mat.HasProperty("_FresnelIntensity") ? mat.GetFloat("_FresnelIntensity") : 0.7f,
                    reflection = mat.HasProperty("_ReflectionStrength") ? mat.GetFloat("_ReflectionStrength") : 0.2f
                });
            }
        }

        void ApplyGlass(float visible)
        {
            visible = Mathf.Clamp01(visible);
            for (int i = 0; i < _glassMaterials.Count; i++)
            {
                Material mat = _glassMaterials[i];
                if (mat == null)
                    continue;
                GlassState rest = _glassRest[i];
                if (mat.HasProperty("_BaseAlpha"))
                    mat.SetFloat("_BaseAlpha", rest.baseAlpha * visible);
                if (mat.HasProperty("_RimAlpha"))
                    mat.SetFloat("_RimAlpha", rest.rimAlpha * visible);
                if (mat.HasProperty("_FresnelIntensity"))
                    mat.SetFloat("_FresnelIntensity", rest.fresnel * visible);
                if (mat.HasProperty("_ReflectionStrength"))
                    mat.SetFloat("_ReflectionStrength", rest.reflection * visible);
            }

            for (int i = 0; i < _glassRenderers.Count; i++)
            {
                if (_glassRenderers[i] != null)
                    _glassRenderers[i].enabled = visible > 0.02f;
            }
        }

        void RestoreGlass(float visible)
        {
            ApplyGlass(visible);
            if (visible < 0.999f)
                return;

            for (int i = 0; i < _glassRenderers.Count; i++)
            {
                if (_glassRenderers[i] != null)
                    _glassRenderers[i].enabled = true;
            }
        }

        float CurrentFade()
        {
            if (_mode != Mode.Entering && _mode != Mode.Leaving)
                return 0f;

            float t = Mathf.Clamp01(_transition);
            if (t < 0.38f)
                return Smooth(t / 0.38f) * 0.18f;
            if (t < 0.58f)
                return Mathf.Lerp(0.18f, 0.92f, Smooth((t - 0.38f) / 0.20f));
            return Mathf.Lerp(0.92f, 0f, Smooth((t - 0.58f) / 0.42f));
        }

        void DrawHint()
        {
            string text;
            float alpha;
            if (_mode == Mode.Orbit)
            {
                text = "Press Enter to visit the village";
                alpha = 0.42f + 0.16f * Mathf.Sin(_hintPulse * 1.6f);
            }
            else if (_mode == Mode.Walk)
            {
                float remain = _walkHintUntil - Time.time;
                if (remain <= 0f)
                    return;
                text = "Walk the village";
                alpha = 0.62f * Mathf.Clamp01(remain / 1.1f);
            }
            else
                return;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 15;
            style.normal.textColor = new Color(0.93f, 0.95f, 0.98f, alpha);
            GUI.Label(new Rect(0f, Screen.height - 46f, Screen.width, 28f), text, style);
        }

        void BuildFadeTexture()
        {
            _fadeTex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            _fadeTex.SetPixel(0, 0, Color.white);
            _fadeTex.Apply();
        }

        void LockMouse()
        {
            _mouseLook = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void UnlockMouse()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        bool WantsToggle()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null &&
                (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame))
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                return true;
#endif
            return false;
        }

        bool WasdPressed()
        {
            return ReadMove().sqrMagnitude > 0.0001f;
        }

        bool WasEscapePressed()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape))
                return true;
#endif
            return false;
        }

        bool WasClickPressed()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetMouseButtonDown(0))
                return true;
#endif
            return false;
        }

        bool IsRunning()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null &&
                (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed))
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                return true;
#endif
            return false;
        }

        Vector2 ReadMove()
        {
            Vector2 move = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) move.y += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) move.y -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) move.x += 1f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) move.x -= 1f;
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (move.sqrMagnitude < 0.0001f)
            {
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move.y += 1f;
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move.y -= 1f;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move.x += 1f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move.x -= 1f;
            }
#endif
            return move;
        }

        Vector2 ReadLookDelta()
        {
            Vector2 delta = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
            if (_mouseLook && Mouse.current != null)
                delta += Mouse.current.delta.ReadValue();
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (_mouseLook && delta.sqrMagnitude < 0.0001f)
                delta += new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 12f;
#endif
            return delta;
        }
    }
}
