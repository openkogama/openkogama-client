using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
public class TouchControls : MonoBehaviour
{
    private const string PinnedKeys = "touchPinnedKeys";
    private const int PinnedLimit = 4;
    private const float StickRadius = 58f;
    private const float StickDeadZone = 0.1f;
    private const float StickFull = 0.8f;
    private const float LookScale = 0.5f;
    private const float LookDegrees = 0.5f;
    private const float TapTime = 0.35f;
    private const float InterfaceScale = 1.4f;
    private readonly HashSet<int> enlarged = new HashSet<int>();
    private float enlargeAt;
    private static float firstRatio;
    private const float SampleTime = 5f;
    private const float SlowFrame = 1f / 50f;
    private static readonly float[] reaches = { 1.8f, 1.4f, 1.1f };
    private int reach;
    private bool reaching;
    private static readonly float[] sharpnessSteps = { 1.5f, 1.2f, 1f, 0.8f };
    private int sharpness;
    private int sampleFrame;
    private float sampleAt;
    private float tookBefore;
    private const float TapDistance = 10f;
    private const float ShortestPress = 0.08f;
    private const float GlideFade = 11f;
    private static readonly KeyCode[] drawerKeys =
    {
        KeyCode.Z, KeyCode.X, KeyCode.C, KeyCode.V, KeyCode.B, KeyCode.L, KeyCode.F, KeyCode.G, KeyCode.R,
        KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9
    };
    private static readonly Dictionary<KeyCode, Press> presses = new Dictionary<KeyCode, Press>();
    private static TouchControls instance;
    private static bool locked;
    private static bool? available;

    private readonly List<Control> controls = new List<Control>();
    private readonly Dictionary<int, Finger> fingers = new Dictionary<int, Finger>();
    private readonly List<int> lost = new List<int>();
    private readonly List<KeyCode> pinned = new List<KeyCode>();
    private readonly List<KeyCode> pressed = new List<KeyCode>();
    private GameObject root;
    private RectTransform stickBase;
    private RectTransform stickKnob;
    private CanvasGroup stickGroup;
    private Sprite disc;
    private Sprite ring;
    private Font font;
    private Vector2 stickCenter;
    private Vector2 glide;
    private float unit = 1f;
    private int width;
    private int height;
    private int moving = -1;
    private bool drawer;
    private Control chat;
    private ChatControllerUGUI chatPanel;
    private float chatAt;

    private class Press
    {
        public bool held;
        public bool releasing;
        public float at;
        public int downFrame = -1;
        public int upFrame = -1;
    }

    private class Finger
    {
        public Control control;
        public Vector2 start;
        public Vector2 last;
        public Vector2 speed;
        public float at;
        public int frame;
        public bool turning;
        public bool moved;
    }

    private class Control
    {
        public KeyCode key;
        public Action tapped;
        public Func<bool> visible;
        public Vector2 anchor;
        public Vector2 offset;
        public float radius;
        public bool turns;
        public RectTransform rect;
        public Image back;
        public Graphic front;
        public int finger = -1;
        public float glow;
        public Vector2 center;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern float BrowserPixelRatio();
    [DllImport("__Internal")]
    private static extern void BrowserVibrate(int milliseconds);

    [DllImport("__Internal")]
    private static extern void BrowserSharpness(float ratio);

    [DllImport("__Internal")]
    private static extern void BrowserChatZone(float x, float y, float width, float height);

    [DllImport("__Internal")]
    private static extern string BrowserChatTake();
#else
    private static float BrowserPixelRatio()
    {
        return Screen.dpi > 0f ? Mathf.Max(1f, Screen.dpi / 160f) : 1f;
    }

    private static void BrowserVibrate(int milliseconds)
    {
    }

    private static void BrowserSharpness(float ratio)
    {
    }

    private static void BrowserChatZone(float x, float y, float width, float height)
    {
    }

    private static string BrowserChatTake()
    {
        return string.Empty;
    }
#endif

    public static bool Available => available ??= Application.platform == RuntimePlatform.WebGLPlayer && (Application.isMobilePlatform || Application.absoluteURL.Contains("touch=1"));
    public static float PixelRatio { get; private set; } = 1f;
    public static float Softened => firstRatio > 0f ? PixelRatio / firstRatio : 1f;
    public static bool Active { get; private set; }
    public static Vector2 Move { get; private set; }
    public static Vector2 Look { get; private set; }
    public static Vector2 Turn { get; private set; }

    public static bool CursorLocked
    {
        get
        {
            return Available ? locked : Cursor.lockState == CursorLockMode.Locked;
        }
        set
        {
            if (Available)
            {
                locked = value;
                return;
            }
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Begin()
    {
        if (Available && instance == null)
        {
            GameObject host = new GameObject("TouchControls");
            DontDestroyOnLoad(host);
            instance = host.AddComponent<TouchControls>();
            Time.maximumDeltaTime = 0.1f;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = false;
#endif
        }
    }

    private static bool Hidden(KeyCode key)
    {
        return Active && key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6;
    }

    public static bool GetKey(KeyCode key)
    {
        return (presses.TryGetValue(key, out Press press) && press.held) || (!Hidden(key) && Input.GetKey(key));
    }

    public static bool GetKeyDown(KeyCode key)
    {
        return (presses.TryGetValue(key, out Press press) && press.downFrame == Time.frameCount) || (!Hidden(key) && Input.GetKeyDown(key));
    }

    public static bool GetKeyUp(KeyCode key)
    {
        return (presses.TryGetValue(key, out Press press) && press.upFrame == Time.frameCount) || (!Hidden(key) && Input.GetKeyUp(key));
    }

    public static float Axis(string name)
    {
        if (!Active)
        {
            return 0f;
        }
        return name == "Mouse X" ? Look.x : name == "Mouse Y" ? Look.y : 0f;
    }

    private static void Down(KeyCode key)
    {
        if (key == KeyCode.None)
        {
            return;
        }
        if (!presses.TryGetValue(key, out Press press))
        {
            press = presses[key] = new Press();
        }
        press.releasing = false;
        if (!press.held)
        {
            press.held = true;
            press.at = Time.unscaledTime;
            press.downFrame = Time.frameCount;
        }
    }

    private static void Up(KeyCode key)
    {
        if (presses.TryGetValue(key, out Press press) && press.held)
        {
            press.releasing = true;
        }
    }

    private void Awake()
    {
        disc = Draw((x, y) => Mathf.Sqrt(x * x + y * y) - 0.96f);
        ring = Draw((x, y) => Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 0.92f) - 0.04f);
        foreach (string name in PlayerPrefs.GetString(PinnedKeys, string.Empty).Split(','))
        {
            if (Enum.TryParse(name, out KeyCode key) && Array.IndexOf(drawerKeys, key) >= 0 && !pinned.Contains(key) && pinned.Count < PinnedLimit)
            {
                pinned.Add(key);
            }
        }
        root = new GameObject("Canvas", typeof(Canvas));
        root.transform.SetParent(transform, false);
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        stickBase = Picture("Stick", root.transform, ring, 0.55f);
        stickGroup = stickBase.gameObject.AddComponent<CanvasGroup>();
        stickKnob = Picture("Knob", stickBase, disc, 0.6f);
        Build();
        root.SetActive(false);
    }

    private void Build()
    {
        Vector2 right = Vector2.right;
        Vector2 top = Vector2.up;
        Add(KeyCode.Space, right, new Vector2(-76f, 74f), 42f, true, Draw((x, y) => Mathf.Min(Line(x, y, -0.42f, -0.12f, 0f, 0.3f), Line(x, y, 0.42f, -0.12f, 0f, 0.3f)) - 0.09f));
        Add(KeyCode.Mouse0, right, new Vector2(-172f, 62f), 35f, true, Draw((x, y) =>
        {
            float far = Mathf.Sqrt(x * x + y * y);
            float cross = Mathf.Min(Mathf.Min(Line(x, y, 0f, 0.3f, 0f, 0.55f), Line(x, y, 0f, -0.3f, 0f, -0.55f)), Mathf.Min(Line(x, y, 0.3f, 0f, 0.55f, 0f), Line(x, y, -0.3f, 0f, -0.55f, 0f)));
            return Mathf.Min(Mathf.Min(Mathf.Abs(far - 0.4f) - 0.05f, far - 0.1f), cross - 0.05f);
        }));
        Add(KeyCode.E, right, new Vector2(-150f, 138f), 28f, true, null);
        Control menu = Add(KeyCode.None, top, new Vector2(232f, -66f), 19f, false, Draw((x, y) => Mathf.Min(Line(x, y, -0.38f, 0f, 0.38f, 0f), Mathf.Min(Line(x, y, -0.38f, 0.3f, 0.38f, 0.3f), Line(x, y, -0.38f, -0.3f, 0.38f, -0.3f))) - 0.07f));
        menu.tapped = () => MVGameControllerDesktop.CursorLock(false);
        chat = Add(KeyCode.None, top, new Vector2(232f, -110f), 19f, false, Draw((x, y) => Mathf.Min(Box(x, y - 0.08f, 0.42f, 0.28f) - 0.08f, Line(x, y, -0.18f, -0.25f, -0.28f, -0.5f) - 0.08f)));
        Control more = Add(KeyCode.None, top, new Vector2(232f, -154f), 19f, false, Draw((x, y) => Mathf.Min(Line(x, y, 0f, 0f, 0f, 0f), Mathf.Min(Line(x, y, -0.36f, 0f, -0.36f, 0f), Line(x, y, 0.36f, 0f, 0.36f, 0f))) - 0.11f));
        more.tapped = () => drawer = !drawer;
        for (int i = 0; i < drawerKeys.Length; i++)
        {
            KeyCode key = drawerKeys[i];
            int column = i % 9;
            Control control = Add(key, new Vector2(0.5f, 1f), new Vector2((column - 4) * 48f - 14f, -200f - i / 9 * 48f), 21f, false, null);
            control.visible = () => drawer;
            control.tapped = () => Pin(key);
        }
        for (int i = 0; i < PinnedLimit; i++)
        {
            int slot = i;
            Control control = Add(KeyCode.None, top, new Vector2(278f, -66f - i * 44f), 19f, false, null);
            control.visible = () => slot < pinned.Count && !drawer;
        }
    }

    private Control Add(KeyCode key, Vector2 anchor, Vector2 offset, float radius, bool turns, Sprite icon)
    {
        Control control = new Control { key = key, anchor = anchor, offset = offset, radius = radius, turns = turns };
        control.rect = Picture("Button", root.transform, disc, 1f);
        control.back = control.rect.GetComponent<Image>();
        if (icon != null)
        {
            control.front = Picture("Icon", control.rect, icon, 0.95f).GetComponent<Image>();
        }
        controls.Add(control);
        return control;
    }

    private void Pin(KeyCode key)
    {
        drawer = false;
        if (pinned.Contains(key))
        {
            return;
        }
        if (pinned.Count == PinnedLimit)
        {
            pinned.RemoveAt(0);
        }
        pinned.Add(key);
        PlayerPrefs.SetString(PinnedKeys, string.Join(",", pinned));
    }

    private static bool Typing()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        return selected != null && selected.TryGetComponent(out InputField field) && field.isFocused;
    }

    private void Update()
    {
        Enlarge();
        Sharpen();
        Settle();
        bool active = locked && MVGameControllerBase.IsInitialized && MVGameControllerBase.PlayModeUI != null && !MVGameControllerBase.PlayModeUI.IsInPauseMenu && !ClientScripts.Blocking && !Typing();
        if (active != Active)
        {
            Active = active;
            Release();
            root.SetActive(active);
        }
        Chat();
        if (!active)
        {
            return;
        }
        Layout();
        Look = Vector2.zero;
        Turn = Vector2.zero;
        Vector2 turn = Read();
        if (turn == Vector2.zero && !Turning())
        {
            glide *= Mathf.Exp(-GlideFade * Time.unscaledDeltaTime);
            turn = glide * Time.unscaledDeltaTime;
        }
        float pace = Time.unscaledDeltaTime > 0f ? turn.magnitude / Time.unscaledDeltaTime : 0f;
        turn *= Mathf.Lerp(0.8f, 1.5f, pace / 1400f);
        Look = turn * LookScale;
        Turn = turn * LookDegrees;
        Steer();
        Animate();
    }

    private void Chat()
    {
        if (chatPanel == null && Time.unscaledTime >= chatAt)
        {
            chatAt = Time.unscaledTime + 1f;
            chatPanel = FindFirstObjectByType<ChatControllerUGUI>();
        }
        Rect zone = Rect.zero;
        if (chatPanel != null && !ClientScripts.Blocking && chatPanel.CanWrite)
        {
            zone = Active ? new Rect(chat.center - Vector2.one * (chat.radius * unit), Vector2.one * (chat.radius * 2f * unit)) : chatPanel.WritingArea();
        }
        BrowserChatZone(zone.x / Screen.width, 1f - zone.yMax / Screen.height, zone.width / Screen.width, zone.height / Screen.height);
        string text = BrowserChatTake();
        if (!string.IsNullOrWhiteSpace(text) && chatPanel != null)
        {
            chatPanel.MessageController.Submit(text);
        }
    }

    private void Enlarge()
    {
        if (Time.unscaledTime < enlargeAt && Screen.width == width)
        {
            return;
        }
        enlargeAt = Time.unscaledTime + 0.5f;
        PixelRatio = Mathf.Max(0.5f, BrowserPixelRatio());
        firstRatio = firstRatio > 0f ? firstRatio : PixelRatio;
        foreach (Canvas canvas in InterfaceCache.Canvases)
        {
            if (canvas == null || !enlarged.Add(canvas.GetInstanceID()) || !canvas.TryGetComponent(out CanvasScaler scaler))
            {
                continue;
            }
            if (scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
            {
                scaler.referenceResolution /= InterfaceScale;
            }
            else
            {
                scaler.scaleFactor *= InterfaceScale;
            }
            if (Application.absoluteURL.Contains("touch=1"))
            {
                Debug.Log("canvas " + scaler.name + " " + scaler.uiScaleMode + " " + scaler.referenceResolution + " " + scaler.scaleFactor);
            }
        }
    }

    private void Sharpen()
    {
        if (!Active || Time.timeSinceLevelLoad < 10f)
        {
            sampleAt = Time.unscaledTime;
            sampleFrame = Time.frameCount;
            return;
        }
        float passed = Time.unscaledTime - sampleAt;
        if (!reaching)
        {
            reaching = true;
            Reach();
        }
        if (passed < SampleTime)
        {
            return;
        }
        float took = passed / Mathf.Max(1, Time.frameCount - sampleFrame);
        sampleAt = Time.unscaledTime;
        sampleFrame = Time.frameCount;
        if (sharpness < 0)
        {
            if (took > SlowFrame && reach < reaches.Length - 1)
            {
                reach++;
                Reach();
            }
            return;
        }
        if (tookBefore > 0f && took > tookBefore * 0.93f)
        {
            BrowserSharpness(sharpnessSteps[sharpness - 1]);
            sharpness = -1;
            return;
        }
        if (took < SlowFrame)
        {
            tookBefore = 0f;
            return;
        }
        if (sharpness == sharpnessSteps.Length - 1)
        {
            sharpness = -1;
            return;
        }
        tookBefore = took;
        sharpness++;
        BrowserSharpness(sharpnessSteps[sharpness]);
    }

    private void Reach()
    {
        CullingApiWrapper.ChangeDistances(reaches[reach], MVGameControllerBase.MainCameraManager.MainCamera);
    }

    private void Settle()
    {
        foreach (Press press in presses.Values)
        {
            if (press.held && press.releasing && Time.frameCount > press.downFrame && Time.unscaledTime - press.at >= ShortestPress)
            {
                press.held = false;
                press.releasing = false;
                press.upFrame = Time.frameCount;
            }
        }
    }

    private void Release()
    {
        pressed.Clear();
        pressed.AddRange(presses.Keys);
        foreach (KeyCode key in pressed)
        {
            Up(key);
        }
        foreach (Control control in controls)
        {
            control.finger = -1;
        }
        fingers.Clear();
        moving = -1;
        drawer = false;
        Move = Vector2.zero;
        Look = Vector2.zero;
        Turn = Vector2.zero;
        glide = Vector2.zero;
    }

    private void Layout()
    {
        if (width != Screen.width || height != Screen.height)
        {
            width = Screen.width;
            height = Screen.height;
            unit = Mathf.Max(0.5f, BrowserPixelRatio()) * Mathf.Clamp(Mathf.Min(width, height) / Mathf.Max(0.5f, BrowserPixelRatio()) / 330f, 1f, 1.4f);
        }
        if (font == null)
        {
            Text text = FindFirstObjectByType<Text>();
            font = text != null ? text.font : null;
        }
        for (int i = 0; i < controls.Count; i++)
        {
            Control control = controls[i];
            int slot = i - (controls.Count - PinnedLimit);
            if (slot >= 0)
            {
                KeyCode key = slot < pinned.Count ? pinned[slot] : KeyCode.None;
                if (key != control.key && control.finger < 0)
                {
                    control.key = key;
                    if (control.front is Text label)
                    {
                        label.text = Label(key);
                    }
                }
            }
            control.rect.gameObject.SetActive(control.visible == null || control.visible());
            control.center = new Vector2(control.anchor.x * width, control.anchor.y * height) + control.offset * unit;
            control.rect.position = control.center;
            control.rect.sizeDelta = Vector2.one * (control.radius * 2f * unit);
            if (control.front == null && font != null)
            {
                control.front = Write(control);
            }
            if (control.front is Text front)
            {
                front.fontSize = Mathf.RoundToInt(control.radius * 0.95f * unit);
            }
            else if (control.front != null)
            {
                control.front.rectTransform.sizeDelta = control.rect.sizeDelta;
            }
        }
    }

    private Vector2 Read()
    {
        Vector2 turn = Vector2.zero;
        lost.Clear();
        lost.AddRange(fingers.Keys);
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            bool over = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
            if (!fingers.TryGetValue(touch.fingerId, out Finger finger))
            {
                if (touch.phase == TouchPhase.Began)
                {
                    Land(touch);
                }
                continue;
            }
            if (over)
            {
                continue;
            }
            lost.Remove(touch.fingerId);
            Vector2 step = touch.position - finger.last;
            finger.last = touch.position;
            finger.moved |= (touch.position - finger.start).magnitude > TapDistance * unit;
            if (touch.fingerId == moving || !finger.turning)
            {
                continue;
            }
            step /= unit;
            turn += step;
            if (Time.unscaledDeltaTime > 0f)
            {
                finger.speed = Vector2.Lerp(finger.speed, step / Time.unscaledDeltaTime, 0.35f);
            }
        }
        foreach (int id in lost)
        {
            Lift(id);
        }
        return turn;
    }

    private void Land(Touch touch)
    {
        Finger finger = new Finger { start = touch.position, last = touch.position, at = Time.unscaledTime, frame = Time.frameCount };
        fingers[touch.fingerId] = finger;
        Control nearest = null;
        float best = float.MaxValue;
        foreach (Control control in controls)
        {
            float away = (touch.position - control.center).magnitude / unit;
            if (control.finger < 0 && control.rect.gameObject.activeSelf && away < control.radius * 1.2f + 4f && away - control.radius < best)
            {
                best = away - control.radius;
                nearest = control;
            }
        }
        if (nearest != null)
        {
            finger.control = nearest;
            finger.turning = nearest.turns;
            nearest.finger = touch.fingerId;
            Down(nearest.key);
            BrowserVibrate(8);
        }
        else if (moving < 0 && touch.position.x < width * 0.42f)
        {
            moving = touch.fingerId;
            stickCenter = touch.position;
        }
        else
        {
            finger.turning = true;
            glide = Vector2.zero;
        }
    }

    private static bool Tapped(Finger finger)
    {
        return Time.unscaledTime - finger.at < TapTime || Time.frameCount - finger.frame <= 4;
    }

    private void Lift(int id)
    {
        Finger finger = fingers[id];
        fingers.Remove(id);
        KeyCode label = KeyCode.None;
        if (finger.control == null && !finger.moved && Tapped(finger))
        {
            label = ClientScripts.KeyAt(finger.start, unit);
            if (Application.absoluteURL.Contains("touch=1"))
            {
                Debug.Log("tap " + finger.start / unit + " " + label);
            }
        }
        else if (Application.absoluteURL.Contains("touch=1"))
        {
            Debug.Log("touch " + finger.start / unit + " " + finger.control?.key + " " + finger.moved + " " + (Time.unscaledTime - finger.at) + " " + (Time.frameCount - finger.frame));
        }
        if (label != KeyCode.None)
        {
            Down(label);
            Up(label);
            BrowserVibrate(8);
        }
        if (id == moving)
        {
            moving = -1;
        }
        else if (finger.control != null)
        {
            finger.control.finger = -1;
            Up(finger.control.key);
            finger.control.tapped?.Invoke();
        }
        else if (label == KeyCode.None && !finger.moved && Tapped(finger))
        {
            Down(KeyCode.Mouse0);
            Up(KeyCode.Mouse0);
        }
        if (finger.turning && finger.moved)
        {
            glide = Vector2.ClampMagnitude(finger.speed, 900f) * 0.45f;
        }
    }

    private bool Turning()
    {
        foreach (Finger finger in fingers.Values)
        {
            if (finger.turning && finger.moved)
            {
                return true;
            }
        }
        return false;
    }

    private void Steer()
    {
        Vector2 move = Vector2.zero;
        float reach = StickRadius * unit;
        if (moving >= 0 && fingers.TryGetValue(moving, out Finger finger))
        {
            Vector2 pull = finger.last - stickCenter;
            if (pull.magnitude > reach)
            {
                stickCenter = finger.last - pull.normalized * reach;
                pull = finger.last - stickCenter;
            }
            float strength = Mathf.InverseLerp(StickDeadZone, StickFull, pull.magnitude / reach);
            move = pull.normalized * strength;
            stickKnob.anchoredPosition = pull;
        }
        else
        {
            stickKnob.anchoredPosition = Vector2.Lerp(stickKnob.anchoredPosition, Vector2.zero, 1f - Mathf.Exp(-20f * Time.unscaledDeltaTime));
        }
        Move = move;
        Hold(KeyCode.W, move.y > 0.35f || (move.y > 0f && move.y >= Mathf.Abs(move.x)));
        Hold(KeyCode.S, move.y < -0.35f || (move.y < 0f && -move.y >= Mathf.Abs(move.x)));
        Hold(KeyCode.D, move.x > 0.35f || (move.x > 0f && move.x > Mathf.Abs(move.y)));
        Hold(KeyCode.A, move.x < -0.35f || (move.x < 0f && -move.x > Mathf.Abs(move.y)));
    }

    private static void Hold(KeyCode key, bool hold)
    {
        if (hold)
        {
            Down(key);
        }
        else
        {
            Up(key);
        }
    }

    private void Animate()
    {
        float fast = 1f - Mathf.Exp(-22f * Time.unscaledDeltaTime);
        float slow = 1f - Mathf.Exp(-9f * Time.unscaledDeltaTime);
        Vector2 home = new Vector2(104f, 76f) * unit;
        stickBase.sizeDelta = Vector2.one * (StickRadius * 2f * unit);
        stickKnob.sizeDelta = Vector2.one * (StickRadius * 0.86f * unit);
        stickBase.position = moving >= 0 ? stickCenter : Vector2.Lerp(stickBase.position, home, slow);
        stickGroup.alpha = Mathf.Lerp(stickGroup.alpha, moving >= 0 ? 1f : 0.45f, fast);
        foreach (Control control in controls)
        {
            bool down = control.finger >= 0;
            control.glow = Mathf.Lerp(control.glow, down ? 1f : 0f, down ? fast * 1.5f : slow);
            control.back.color = Color.Lerp(new Color(0.05f, 0.08f, 0.12f, 0.42f), new Color(1f, 1f, 1f, 0.72f), control.glow);
            if (control.front != null)
            {
                control.front.color = Color.Lerp(new Color(1f, 1f, 1f, 0.92f), new Color(0.05f, 0.08f, 0.12f, 1f), control.glow);
            }
            control.rect.localScale = Vector3.one * (1f - 0.1f * control.glow);
        }
    }

    private static string Label(KeyCode key)
    {
        return key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9 ? (key - KeyCode.Alpha0).ToString() : key == KeyCode.None ? string.Empty : key.ToString();
    }

    private Text Write(Control control)
    {
        GameObject host = new GameObject("Label", typeof(RectTransform));
        host.transform.SetParent(control.rect, false);
        Text text = host.AddComponent<Text>();
        text.font = font;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        text.text = Label(control.key);
        return text;
    }

    private static RectTransform Picture(string name, Transform parent, Sprite sprite, float alpha)
    {
        GameObject host = new GameObject(name, typeof(RectTransform));
        host.transform.SetParent(parent, false);
        Image image = host.AddComponent<Image>();
        image.sprite = sprite;
        image.color = new Color(1f, 1f, 1f, alpha);
        image.raycastTarget = false;
        return image.rectTransform;
    }

    private static float Line(float x, float y, float ax, float ay, float bx, float by)
    {
        Vector2 from = new Vector2(x - ax, y - ay);
        Vector2 span = new Vector2(bx - ax, by - ay);
        float along = span.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(from, span) / span.sqrMagnitude) : 0f;
        return (from - span * along).magnitude;
    }

    private static float Box(float x, float y, float halfWidth, float halfHeight)
    {
        Vector2 gap = new Vector2(Mathf.Abs(x) - halfWidth, Mathf.Abs(y) - halfHeight);
        return Vector2.Max(gap, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(gap.x, gap.y), 0f);
    }

    private static Sprite Draw(Func<float, float, float> shape)
    {
        const int size = 128;
        Color32[] pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            float x = (i % size + 0.5f) / size * 2f - 1f;
            float y = (i / size + 0.5f) / size * 2f - 1f;
            byte alpha = (byte)(Mathf.Clamp01(0.5f - shape(x, y) * size * 0.5f) * 255f);
            pixels[i] = new Color32(255, 255, 255, alpha);
        }
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.HideAndDontSave };
        texture.SetPixels32(pixels);
        texture.Apply(true, true);
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }
}
