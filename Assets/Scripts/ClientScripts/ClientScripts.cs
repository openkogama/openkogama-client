using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using AOT;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;

[DefaultExecutionOrder(-10000)]
public unsafe class ClientScripts : MonoBehaviour
{
    private const int ManifestLimit = 1 << 20;
    private const int FileLimit = 1 << 20;
    private const int FileCount = 1024;
    private const int TotalLimit = 16 << 20;
    private const int MessageLimit = 64 << 10;
    private const int QueueLimit = 256;
    private const int Pullers = 4;
    private const int WantedLimit = 65536;
    private const int LogLimit = 4 << 20;
    private const long DownloadsLimit = 256L << 20;
    private const float SyncInterval = 5f;
    private const float RetryAfter = 30f;
    private const float WatchInterval = 1f;
    private const float WorldDelay = 0.5f;

    private enum State
    {
        Ready,
        Loading,
        Failed
    }

    private class Wanted
    {
        public State state;
        public float since;
    }

    private static ClientScripts instance;
    private static ScriptsNative.Callbacks callbacks;
    private static readonly KeyCode[] keys = Keys();

    private readonly Dictionary<string, string> applied = new Dictionary<string, string>();
    private readonly List<KeyValuePair<string, byte[]>> outgoing = new List<KeyValuePair<string, byte[]>>();
    private readonly Dictionary<string, Wanted> wanted = new Dictionary<string, Wanted>();
    private readonly Queue<string> waiting = new Queue<string>();
    private readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
    private readonly ScriptsRenderer renderer = new ScriptsRenderer();
    private ScriptsNative.Output output;
    private ScriptsPointerInput pointer;
    private StreamWriter log;
    private string root;
    private string key = string.Empty;
    private string folder;
    private string store;
    private string downloads;
    private bool started;
    private bool reachable = true;
    private bool conversing;
    private bool worldReady;
    private bool nudged;
    private bool touched;
    private int pulling;
    private int written;
    private float worldAt = -1f;
    private float watchAt;
    private string announced = string.Empty;
    private TouchScreenKeyboard keyboard;
    private string keyboardText = string.Empty;

    public static bool Blocking => instance != null && instance.output.blocking != 0;
    public static bool WithholdsMouse => instance != null && (instance.output.mouse != 0 || instance.output.blocking != 0);
    public static bool WithholdsKeyboard => instance != null && (instance.output.typing != 0 || instance.output.blocking != 0);

    public static bool Withholds(KeyCode code)
    {
        return (code >= KeyCode.Mouse0 && code <= KeyCode.Mouse6 ? WithholdsMouse : WithholdsKeyboard) || IsConsumed(code);
    }

    public static bool IsConsumed(KeyCode code)
    {
        return instance != null && instance.started && instance.output.scripts > 0 && ScriptsNative.scripts_consumed((int)code) != 0;
    }

    public static void Connect(string sessionUrl)
    {
        int session = sessionUrl.IndexOf("/session", StringComparison.Ordinal);
        if (session < 0 || !sessionUrl.StartsWith("http", StringComparison.Ordinal) || instance != null)
        {
            return;
        }
        GameObject host = new GameObject("ClientScripts");
        DontDestroyOnLoad(host);
        instance = host.AddComponent<ClientScripts>();
        try
        {
            instance.Open(sessionUrl.Substring(0, session), Parameter(sessionUrl, "key"));
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            Destroy(host);
            instance = null;
        }
    }

    private static string HomeFolder()
    {
        if (Application.isEditor || Application.isMobilePlatform || Application.platform == RuntimePlatform.WebGLPlayer)
        {
            return Application.persistentDataPath;
        }
        return Path.GetDirectoryName(Application.dataPath);
    }

    private void Open(string url, string value)
    {
        root = url;
        key = value;
        foreach (char c in value)
        {
            if (!IsAsciiLetterOrDigit(c) && c != '-' && c != '_')
            {
                key = string.Empty;
                break;
            }
        }
        string home = HomeFolder();
        string cache = Path.Combine(Application.temporaryCachePath, "scripts");
        folder = Path.Combine(cache, Place(root));
        store = Path.Combine(cache, ".files");
        downloads = Path.Combine(cache, ".downloads");
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
        Directory.CreateDirectory(folder);
        Directory.CreateDirectory(store);
        Directory.CreateDirectory(downloads);
        Prune();
        try
        {
            log = new StreamWriter(Path.Combine(home, "scripts.log"), append: false, new UTF8Encoding(false)) { AutoFlush = true };
        }
        catch (Exception)
        {
            log = null;
        }
        callbacks = new ScriptsNative.Callbacks
        {
            log = OnLog,
            send = OnSend,
            want = OnWant,
            font = OnFont,
            position = OnPosition,
            word = OnWord,
            copy = OnCopy,
            parts = OnParts,
            hide = OnHide,
            restore = OnRestore,
            cursor = OnCursor,
            suppress = OnSuppress
        };
        StartCoroutine(Begin(Path.Combine(home, "scripts")));
    }

    private IEnumerator Begin(string local)
    {
        yield return ScriptsFonts.Load();
        started = ScriptsNative.scripts_start(ref callbacks, Text(local), Text(folder)) != 0;
        StartCoroutine(Syncing());
        StartCoroutine(Painting());
    }

    private static byte[] Text(string value)
    {
        return Encoding.UTF8.GetBytes(value + "\0");
    }

    private static string Text(byte* value)
    {
        int length = 0;
        while (value[length] != 0)
        {
            length++;
        }
        return Encoding.UTF8.GetString(value, length);
    }

    private static int Fill(byte[] source, byte* target, int capacity)
    {
        int length = Math.Min(source.Length, capacity);
        for (int i = 0; i < length; i++)
        {
            target[i] = source[i];
        }
        return length;
    }

    private static void Log(string text)
    {
        Debug.Log("[scripts] " + text);
        if (instance?.log == null || instance.written > LogLimit)
        {
            return;
        }
        instance.written += text.Length;
        instance.log.WriteLine(instance.written > LogLimit ? "the log is full" : text);
    }

    private void Update()
    {
        if (!started)
        {
            return;
        }
        float now = Time.realtimeSinceStartup;
        Follow(now);
        Feed();
        if (now >= watchAt)
        {
            watchAt = now + WatchInterval;
            ScriptsNative.scripts_watch();
        }
        float scale = Scale();
        ScriptsNative.scripts_frame(Time.unscaledDeltaTime, Mathf.Floor(Screen.width / scale), Mathf.Floor(Screen.height / scale), scale, out output);
        renderer.Load(output);
        output.vertices = null;
        output.indices = null;
        output.commands = null;
        output.textures = null;
        ShowKeyboard();
        Attach();
    }

    private void LateUpdate()
    {
        if (started)
        {
            ScriptsNative.scripts_late();
        }
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!started)
        {
            return;
        }
        if (!focus)
        {
            foreach (KeyCode code in held)
            {
                ScriptsNative.scripts_key((int)code, 0);
            }
            held.Clear();
        }
        ScriptsNative.scripts_focus(focus ? 1 : 0);
    }

    private void OnDestroy()
    {
        if (!started)
        {
            return;
        }
        started = false;
        ScriptsNative.scripts_stop();
        renderer.Release();
        log?.Dispose();
        log = null;
        instance = null;
    }

    private IEnumerator Painting()
    {
        WaitForEndOfFrame end = new WaitForEndOfFrame();
        while (true)
        {
            yield return end;
            renderer.Paint();
        }
    }

    private void Follow(float now)
    {
        bool playing = MVGameControllerBase.JoinState == MVJoinState.Playing;
        if (playing && !worldReady)
        {
            worldReady = true;
            worldAt = now + WorldDelay;
        }
        else if (!playing && worldReady)
        {
            worldReady = false;
            worldAt = -1f;
            ScriptsNative.scripts_loading();
        }
        if (worldAt >= 0f && now >= worldAt)
        {
            worldAt = -1f;
            nudged = true;
            ScriptsNative.scripts_world();
        }
    }

    private static float Scale()
    {
        float unit = Application.isMobilePlatform ? 160f : 96f;
        bool dense = Application.isMobilePlatform || Application.platform == RuntimePlatform.WebGLPlayer;
        return dense && Screen.dpi > 0f ? Mathf.Max(1f, Mathf.Round(Screen.dpi / unit * 4f) / 4f) : 1f;
    }

    private void Feed()
    {
        float scale = Scale();
        bool touching = Input.touchCount > 0;
        if (touching || !touched)
        {
            Vector3 mouse = Input.mousePosition;
            ScriptsNative.scripts_pointer(mouse.x / scale, (Screen.height - mouse.y) / scale, touching ? 1 : 0);
        }
        else if (!held.Contains(KeyCode.Mouse0))
        {
            ScriptsNative.scripts_pointer(-float.MaxValue, -float.MaxValue, 1);
            touched = false;
        }
        touched |= touching;
        if (Input.anyKeyDown || held.Count > 0)
        {
            foreach (KeyCode code in keys)
            {
                bool down = Input.GetKey(code) || Input.GetKeyDown(code);
                if (down && held.Add(code))
                {
                    ScriptsNative.scripts_key((int)code, 1);
                }
                if (held.Contains(code) && !Input.GetKey(code))
                {
                    held.Remove(code);
                    ScriptsNative.scripts_key((int)code, 0);
                }
            }
        }
        Vector2 wheel = Input.mouseScrollDelta;
        if (wheel != Vector2.zero)
        {
            ScriptsNative.scripts_wheel(wheel.x, wheel.y);
        }
        string typed = Input.inputString;
        if (typed.Length > 0 && keyboard == null)
        {
            Write(typed);
        }
    }

    private static void Write(string typed)
    {
        StringBuilder text = new StringBuilder();
        foreach (char c in typed)
        {
            if (c >= ' ' && c != 127)
            {
                text.Append(c);
            }
        }
        if (text.Length > 0)
        {
            ScriptsNative.scripts_write(Text(text.ToString()));
        }
    }

    private static void Press(KeyCode code)
    {
        ScriptsNative.scripts_key((int)code, 1);
        ScriptsNative.scripts_key((int)code, 0);
    }

    private void ShowKeyboard()
    {
        if (!TouchScreenKeyboard.isSupported)
        {
            return;
        }
        if (output.typing == 0)
        {
            if (keyboard != null)
            {
                keyboard.active = false;
                keyboard = null;
            }
            return;
        }
        if (keyboard == null)
        {
            TouchScreenKeyboard.hideInput = true;
            keyboardText = string.Empty;
            keyboard = TouchScreenKeyboard.Open(string.Empty, TouchScreenKeyboardType.Default, autocorrection: false);
            return;
        }
        string text = keyboard.text ?? string.Empty;
        int common = 0;
        while (common < text.Length && common < keyboardText.Length && text[common] == keyboardText[common])
        {
            common++;
        }
        for (int i = common; i < keyboardText.Length; i++)
        {
            Press(KeyCode.Backspace);
        }
        Write(text.Substring(common));
        keyboardText = text;
        if (keyboard.status != TouchScreenKeyboard.Status.Visible)
        {
            Press(keyboard.status == TouchScreenKeyboard.Status.Done ? KeyCode.Return : KeyCode.Escape);
        }
    }

    private void Attach()
    {
        EventSystem system = EventSystem.current;
        if (system == null)
        {
            return;
        }
        if (output.typing != 0 && system.currentSelectedGameObject != null)
        {
            system.SetSelectedGameObject(null);
        }
        BaseInputModule module = system.currentInputModule;
        if (module == null || (module.inputOverride != null && module.inputOverride == pointer))
        {
            return;
        }
        pointer = module.gameObject.GetComponent<ScriptsPointerInput>();
        if (pointer == null)
        {
            pointer = module.gameObject.AddComponent<ScriptsPointerInput>();
        }
        module.inputOverride = pointer;
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.LogCallback))]
    private static void OnLog(byte* text, int length)
    {
        try
        {
            Log(Encoding.UTF8.GetString(text, length));
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.SendCallback))]
    private static int OnSend(byte* name, byte* data, int length)
    {
        try
        {
            string text = Text(name);
            if (instance.key.Length == 0 || !MessageName(text) || length > MessageLimit || instance.outgoing.Count >= QueueLimit)
            {
                return 0;
            }
            byte[] body = new byte[length];
            for (int i = 0; i < length; i++)
            {
                body[i] = data[i];
            }
            instance.outgoing.Add(new KeyValuePair<string, byte[]>(text, body));
            instance.Converse();
            return 1;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return 0;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.WantCallback))]
    private static int OnWant(byte* id, byte* path, int capacity)
    {
        try
        {
            string hash = Text(id);
            Fill(Text(Path.Combine(instance.downloads, hash)), path, capacity);
            return (int)instance.Want(hash);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return (int)State.Failed;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.FontCallback))]
    private static int OnFont(byte* name, byte* data, int capacity)
    {
        try
        {
            byte[] font = ScriptsFonts.Find(Text(name));
            if (font == null)
            {
                return 0;
            }
            return data == null ? font.Length : Fill(font, data, capacity);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return 0;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.PositionCallback))]
    private static int OnPosition(int place, float* value)
    {
        try
        {
            Vector3 position;
            if (place == 0)
            {
                MVLocalPlayer player = MVGameControllerBase.Game?.LocalPlayer;
                MVWorldObjectClient client = player == null ? null : MVGameControllerBase.WOCM?.GetWorldObjectClient(player.WoId);
                if (client == null)
                {
                    return 0;
                }
                position = client.Position;
            }
            else
            {
                MainCameraManager manager = MVGameControllerBase.MainCameraManager;
                if (manager != null && manager.ProtectedTransform != null)
                {
                    position = manager.ProtectedTransform.position;
                }
                else if (Camera.main != null)
                {
                    position = Camera.main.transform.position;
                }
                else
                {
                    return 0;
                }
            }
            value[0] = position.x;
            value[1] = position.y;
            value[2] = position.z;
            return 1;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.WordCallback))]
    private static int OnWord(int word, byte* argument, byte* buffer, int capacity)
    {
        try
        {
            string text = null;
            switch (word)
            {
                case 0:
                    text = MVGameControllerBase.Game?.LocalPlayer?.UserProfileData?.UserName;
                    break;
                case 1:
                    List<GameObject> found = ScriptsHud.Find(Text(argument));
                    if (found.Count > 0)
                    {
                        List<string> names = new List<string>();
                        foreach (Transform child in found[0].transform)
                        {
                            names.Add(child.name);
                        }
                        text = string.Concat(names.ConvertAll(name => name + "\n"));
                    }
                    break;
                case 2:
                    text = GUIUtility.systemCopyBuffer;
                    break;
            }
            return text == null ? -1 : Fill(Encoding.UTF8.GetBytes(text), buffer, capacity);
        }
        catch (Exception)
        {
            return -1;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.CopyCallback))]
    private static void OnCopy(byte* text)
    {
        try
        {
            GUIUtility.systemCopyBuffer = Text(text);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.PartsCallback))]
    private static int OnParts(byte* element, ScriptsNative.Part* items, int capacity)
    {
        try
        {
            int count = 0;
            foreach (GameObject part in ScriptsHud.Find(Text(element)))
            {
                if (count == capacity)
                {
                    break;
                }
                items[count].id = part.GetInstanceID();
                items[count].shown = ScriptsHud.Shown(part) ? 1 : 0;
                items[count].active = part.activeInHierarchy ? 1 : 0;
                count++;
            }
            return count;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return 0;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.HideCallback))]
    private static int OnHide(byte* element, ScriptsNative.Saved* items, int count, int capacity)
    {
        try
        {
            string name = Text(element);
            foreach (GameObject part in ScriptsHud.Find(name))
            {
                int id = part.GetInstanceID();
                int at = 0;
                while (at < count && items[at].id != id)
                {
                    at++;
                }
                if (at == count)
                {
                    if (count == capacity)
                    {
                        break;
                    }
                    Vector3 scale = part.transform.localScale;
                    items[count++] = new ScriptsNative.Saved
                    {
                        id = id,
                        canvas = name.Length == 0 || ScriptsHud.RootCanvas(part) ? 1 : 0,
                        active = part.activeSelf ? 1 : 0,
                        x = scale.x,
                        y = scale.y,
                        z = scale.z
                    };
                }
                if (items[at].canvas == 0)
                {
                    part.transform.localScale = Vector3.zero;
                }
                else if (part.activeSelf)
                {
                    part.SetActive(false);
                }
            }
            return count;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return count;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.RestoreCallback))]
    private static void OnRestore(byte* element, ScriptsNative.Saved* items, int count)
    {
        try
        {
            foreach (GameObject part in ScriptsHud.Find(Text(element)))
            {
                int id = part.GetInstanceID();
                for (int i = 0; i < count; i++)
                {
                    if (items[i].id != id)
                    {
                        continue;
                    }
                    if (items[i].canvas == 0)
                    {
                        part.transform.localScale = new Vector3(items[i].x, items[i].y, items[i].z);
                    }
                    else if (items[i].active != 0)
                    {
                        part.SetActive(true);
                    }
                }
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.CursorCallback))]
    private static int OnCursor(int action, int wasLocked)
    {
        try
        {
            if (action == 0)
            {
                return Cursor.lockState == CursorLockMode.Locked ? 1 : 0;
            }
            DesktopPlayModeController controller = MVGameControllerBase.PlayModeUI as DesktopPlayModeController;
            bool locks = action == 2 && wasLocked != 0 && controller != null && controller.IsPlaying;
            if (action == 2 && !locks)
            {
                return 0;
            }
            CursorLockMode mode = locks ? CursorLockMode.Locked : CursorLockMode.None;
            if (Cursor.lockState != mode)
            {
                Cursor.lockState = mode;
            }
            if (Cursor.visible == locks)
            {
                Cursor.visible = !locks;
            }
            return 0;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return 0;
        }
    }

    [MonoPInvokeCallback(typeof(ScriptsNative.SuppressCallback))]
    private static void OnSuppress()
    {
        MVInputWrapper.SuppressAllInput();
        MVInputWrapper.SuppressInGameInput();
    }

    private IEnumerator Syncing()
    {
        while (true)
        {
            yield return Sync();
            float until = Time.realtimeSinceStartup + SyncInterval;
            while (!nudged && Time.realtimeSinceStartup < until)
            {
                yield return null;
            }
            nudged = false;
        }
    }

    private struct Entry
    {
        public string path;
        public string hash;
    }

    private IEnumerator Sync()
    {
        string text;
        using (UnityWebRequest request = UnityWebRequest.Get(root + "/api/scripts"))
        {
            request.timeout = 15;
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                if (reachable)
                {
                    Log("scripts from " + root + " are out of reach");
                }
                reachable = false;
                yield break;
            }
            text = request.downloadHandler.text;
        }
        reachable = true;
        if (text.Length > ManifestLimit)
        {
            yield break;
        }
        Dictionary<string, List<Entry>> manifest = Parse(text);
        if (manifest.Count > 0)
        {
            Converse();
        }
        HashSet<string> kept = new HashSet<string>();
        List<string> names = new List<string>();
        foreach (KeyValuePair<string, List<Entry>> script in manifest)
        {
            StringBuilder signature = new StringBuilder();
            foreach (Entry entry in script.Value)
            {
                signature.Append(entry.path).Append(':').Append(entry.hash).Append(';');
                kept.Add(entry.hash);
            }
            names.Add(script.Key);
            if (applied.TryGetValue(script.Key, out string known) && known == signature.ToString() && Directory.Exists(Path.Combine(folder, script.Key)))
            {
                continue;
            }
            bool fetched = true;
            foreach (Entry entry in script.Value)
            {
                if (File.Exists(Path.Combine(store, entry.hash)))
                {
                    continue;
                }
                using (UnityWebRequest request = UnityWebRequest.Get(root + "/api/scripts/" + entry.hash))
                {
                    request.timeout = 10;
                    yield return request.SendWebRequest();
                    fetched = request.result == UnityWebRequest.Result.Success && Keep(store, entry.hash, request.downloadHandler.data) && fetched;
                }
            }
            if (fetched && Apply(script.Key, script.Value))
            {
                applied[script.Key] = signature.ToString();
            }
            else
            {
                Log("could not fetch the script " + script.Key + " from " + root);
            }
        }
        Clean(manifest, kept);
        string joined = string.Join(", ", names);
        if (joined != announced)
        {
            announced = joined;
            Log(joined.Length == 0 ? "no scripts from " + root : "scripts from " + root + ": " + joined);
        }
    }

    private void Clean(Dictionary<string, List<Entry>> manifest, HashSet<string> kept)
    {
        try
        {
            foreach (string path in Directory.GetDirectories(folder))
            {
                string name = Path.GetFileName(path);
                if (!manifest.ContainsKey(name) && name[0] != '.')
                {
                    Directory.Delete(path, recursive: true);
                    applied.Remove(name);
                }
            }
            foreach (string path in Directory.GetFiles(store))
            {
                if (!kept.Contains(Path.GetFileName(path)))
                {
                    File.Delete(path);
                }
            }
        }
        catch (IOException exception)
        {
            Log(exception.Message);
        }
    }

    private static bool Keep(string place, string hash, byte[] body)
    {
        if (body == null || body.Length > FileLimit || Sha256(body) != hash)
        {
            return false;
        }
        try
        {
            string target = Path.Combine(place, hash);
            File.WriteAllBytes(target + ".part", body);
            if (File.Exists(target))
            {
                File.Delete(target);
            }
            File.Move(target + ".part", target);
            return true;
        }
        catch (IOException exception)
        {
            Log(exception.Message);
            return false;
        }
    }

    private bool Apply(string name, List<Entry> files)
    {
        string staging = Path.Combine(folder, ".staging-" + name);
        string target = Path.Combine(folder, name);
        try
        {
            if (Directory.Exists(staging))
            {
                Directory.Delete(staging, recursive: true);
            }
            foreach (Entry entry in files)
            {
                string path = Path.Combine(staging, entry.path);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.Copy(Path.Combine(store, entry.hash), path, overwrite: true);
                File.SetLastWriteTimeUtc(path, DateTime.UtcNow);
            }
            if (Directory.Exists(target))
            {
                Directory.Delete(target, recursive: true);
            }
            Directory.Move(staging, target);
            return true;
        }
        catch (IOException exception)
        {
            Log(exception.Message);
            return false;
        }
    }

    private void Prune()
    {
        List<FileInfo> files = new List<FileInfo>();
        long total = 0;
        foreach (FileInfo file in new DirectoryInfo(downloads).GetFiles())
        {
            if (file.Extension == ".part" || DateTime.UtcNow - file.LastWriteTimeUtc > TimeSpan.FromDays(7))
            {
                file.Delete();
                continue;
            }
            total += file.Length;
            files.Add(file);
        }
        files.Sort((a, b) => a.LastWriteTimeUtc.CompareTo(b.LastWriteTimeUtc));
        foreach (FileInfo file in files)
        {
            if (total <= DownloadsLimit)
            {
                break;
            }
            total -= file.Length;
            file.Delete();
        }
    }

    private void Converse()
    {
        if (conversing || key.Length == 0)
        {
            return;
        }
        conversing = true;
        StartCoroutine(Sending());
        StartCoroutine(Polling());
    }

    private State Want(string id)
    {
        if (key.Length == 0 || !ValidHash(id))
        {
            return State.Failed;
        }
        float now = Time.realtimeSinceStartup;
        if (wanted.TryGetValue(id, out Wanted known))
        {
            if (known.state != State.Failed || now - known.since < RetryAfter)
            {
                return known.state;
            }
        }
        else if (wanted.Count >= WantedLimit)
        {
            return State.Failed;
        }
        Wanted entry = new Wanted { state = File.Exists(Path.Combine(downloads, id)) ? State.Ready : State.Loading };
        wanted[id] = entry;
        if (entry.state == State.Loading)
        {
            waiting.Enqueue(id);
            if (pulling < Pullers)
            {
                pulling++;
                StartCoroutine(Pulling());
            }
        }
        return entry.state;
    }

    private IEnumerator Pulling()
    {
        while (waiting.Count > 0)
        {
            string id = waiting.Dequeue();
            bool done;
            using (UnityWebRequest request = UnityWebRequest.Get(root + "/api/scripts/" + id + "?key=" + key))
            {
                request.timeout = 10;
                yield return request.SendWebRequest();
                done = request.result == UnityWebRequest.Result.Success && Keep(downloads, id, request.downloadHandler.data);
            }
            wanted[id].state = done ? State.Ready : State.Failed;
            wanted[id].since = Time.realtimeSinceStartup;
        }
        pulling--;
    }

    private IEnumerator Sending()
    {
        while (true)
        {
            if (outgoing.Count == 0)
            {
                yield return null;
                continue;
            }
            byte[] body = Pack(outgoing);
            outgoing.Clear();
            using (UnityWebRequest request = new UnityWebRequest(root + "/api/scripts/send?key=" + key, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = 5;
                yield return request.SendWebRequest();
            }
        }
    }

    private IEnumerator Polling()
    {
        while (true)
        {
            float asked = Time.realtimeSinceStartup;
            List<KeyValuePair<string, byte[]>> messages = null;
            using (UnityWebRequest request = UnityWebRequest.Get(root + "/api/scripts/poll?key=" + key))
            {
                request.timeout = 30;
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success && request.downloadHandler.data != null)
                {
                    messages = Unpack(request.downloadHandler.data);
                }
            }
            if (messages != null && messages.Count > 0)
            {
                foreach (KeyValuePair<string, byte[]> message in messages)
                {
                    ScriptsNative.scripts_message(Text(message.Key), message.Value, message.Value.Length);
                }
            }
            else if (Time.realtimeSinceStartup - asked < 1f)
            {
                yield return new WaitForSecondsRealtime(2f);
            }
        }
    }

    private static Dictionary<string, List<Entry>> Parse(string text)
    {
        Dictionary<string, List<Entry>> manifest = new Dictionary<string, List<Entry>>();
        long total = 0;
        foreach (string line in text.Split('\n'))
        {
            string[] fields = line.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (fields.Length < 4 || !long.TryParse(fields[3], out long size))
            {
                continue;
            }
            string name = fields[0];
            Entry entry = new Entry { path = fields[1], hash = fields[2] };
            if (!ValidName(name) || !ValidPath(entry.path) || !ValidHash(entry.hash) || size > FileLimit)
            {
                continue;
            }
            if (!manifest.TryGetValue(name, out List<Entry> files))
            {
                files = manifest[name] = new List<Entry>();
            }
            if (files.Count >= FileCount || total + size > TotalLimit)
            {
                continue;
            }
            total += size;
            files.Add(entry);
        }
        foreach (string name in new List<string>(manifest.Keys))
        {
            if (!manifest[name].Exists(e => e.path == "main.lua"))
            {
                manifest.Remove(name);
            }
        }
        return manifest;
    }

    private static byte[] Pack(List<KeyValuePair<string, byte[]>> messages)
    {
        using (MemoryStream stream = new MemoryStream())
        {
            foreach (KeyValuePair<string, byte[]> message in messages)
            {
                byte[] head = Encoding.UTF8.GetBytes(message.Key + " " + message.Value.Length + "\n");
                stream.Write(head, 0, head.Length);
                stream.Write(message.Value, 0, message.Value.Length);
                stream.WriteByte((byte)'\n');
            }
            return stream.ToArray();
        }
    }

    private static List<KeyValuePair<string, byte[]>> Unpack(byte[] body)
    {
        List<KeyValuePair<string, byte[]>> messages = new List<KeyValuePair<string, byte[]>>();
        int at = 0;
        while (at < body.Length)
        {
            int end = Array.IndexOf(body, (byte)'\n', at);
            if (end < 0)
            {
                break;
            }
            string[] head = Encoding.UTF8.GetString(body, at, end - at).Split(' ');
            if (head.Length != 2 || !int.TryParse(head[1], out int size) || size < 0 || size > MessageLimit || end + 1 + size > body.Length)
            {
                break;
            }
            byte[] data = new byte[size];
            Array.Copy(body, end + 1, data, 0, size);
            if (MessageName(head[0]))
            {
                messages.Add(new KeyValuePair<string, byte[]>(head[0], data));
            }
            at = end + 1 + size + 1;
        }
        return messages;
    }

    private static string Parameter(string url, string name)
    {
        int query = url.IndexOf('?');
        if (query < 0)
        {
            return string.Empty;
        }
        foreach (string pair in url.Substring(query + 1).Split('&'))
        {
            if (pair.StartsWith(name + "=", StringComparison.Ordinal))
            {
                return pair.Substring(name.Length + 1);
            }
        }
        return string.Empty;
    }

    private static string Sha256(byte[] body)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] hash = sha.ComputeHash(body);
            StringBuilder text = new StringBuilder(64);
            foreach (byte b in hash)
            {
                text.Append(b.ToString("x2"));
            }
            return text.ToString();
        }
    }

    private static bool IsAsciiLetterOrDigit(char c)
    {
        return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
    }

    private static bool Characters(string text, string others)
    {
        foreach (char c in text)
        {
            if (!IsAsciiLetterOrDigit(c) && others.IndexOf(c) < 0)
            {
                return false;
            }
        }
        return true;
    }

    private static string Place(string url)
    {
        int start = url.IndexOf("://", StringComparison.Ordinal);
        StringBuilder place = new StringBuilder();
        foreach (char c in url.Substring(start < 0 ? 0 : start + 3))
        {
            place.Append(IsAsciiLetterOrDigit(c) || c == '.' || c == '-' ? c : '_');
        }
        return place.ToString();
    }

    private static bool MessageName(string name)
    {
        return name.Length > 0 && name.Length <= 64 && Characters(name, "_.:-");
    }

    private static bool ValidName(string name)
    {
        return name.Length > 0 && name.Length <= 48 && Characters(name, "_-");
    }

    private static bool ValidPath(string path)
    {
        string[] parts = path.Split('/');
        if (path.Length == 0 || path.Length > 260 || parts.Length > 4)
        {
            return false;
        }
        foreach (string part in parts)
        {
            if (part.Length == 0 || part == "." || part == ".." || part.Length > 64 || !Characters(part, "_-."))
            {
                return false;
            }
        }
        string kind = Path.GetExtension(path).ToLowerInvariant();
        return kind == ".lua" || kind == ".png" || kind == ".jpg" || kind == ".jpeg" || kind == ".json" || kind == ".txt";
    }

    private static bool ValidHash(string hash)
    {
        if (hash.Length != 64)
        {
            return false;
        }
        foreach (char c in hash)
        {
            if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f')))
            {
                return false;
            }
        }
        return true;
    }

    private static KeyCode[] Keys()
    {
        List<KeyCode> codes = new List<KeyCode>
        {
            KeyCode.Backspace, KeyCode.Tab, KeyCode.Return, KeyCode.Escape, KeyCode.Space, KeyCode.Quote, KeyCode.Comma, KeyCode.Minus,
            KeyCode.Period, KeyCode.Slash, KeyCode.Semicolon, KeyCode.Equals, KeyCode.LeftBracket, KeyCode.Backslash, KeyCode.RightBracket,
            KeyCode.BackQuote, KeyCode.Delete, KeyCode.Mouse0, KeyCode.Mouse1, KeyCode.Mouse2
        };
        for (KeyCode code = KeyCode.Alpha0; code <= KeyCode.Alpha9; code++)
        {
            codes.Add(code);
        }
        for (KeyCode code = KeyCode.A; code <= KeyCode.Z; code++)
        {
            codes.Add(code);
        }
        for (KeyCode code = KeyCode.Keypad0; code <= KeyCode.F15; code++)
        {
            codes.Add(code);
        }
        for (KeyCode code = KeyCode.RightShift; code <= KeyCode.LeftAlt; code++)
        {
            codes.Add(code);
        }
        return codes.ToArray();
    }
}
