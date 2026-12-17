using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ClientScripts : MonoBehaviour
{
    private const int FileLimit = 4 << 20;
    private const int FileCount = 256;
    private const int TotalLimit = 32 << 20;
    private const float SyncInterval = 30f;
    private const float LocalInterval = 2f;

    private static ClientScripts instance;
    private static readonly Dictionary<KeyCode, string> keyNames = KeyNames();

    private readonly List<ClientScript> scripts = new List<ClientScript>();
    private readonly Dictionary<string, string> signatures = new Dictionary<string, string>();
    private readonly Dictionary<string, byte[]> store = new Dictionary<string, byte[]>();
    private readonly Dictionary<string, long> localStamps = new Dictionary<string, long>();
    private readonly List<KeyValuePair<string, byte[]>> outgoing = new List<KeyValuePair<string, byte[]>>();
    private readonly Dictionary<string, string> downloadStates = new Dictionary<string, string>();
    private readonly Dictionary<string, byte[]> downloads = new Dictionary<string, byte[]>();
    private string root;
    private string key = string.Empty;
    private bool reachable = true;
    private bool conversing;
    private bool worldReady;
    private string announced = string.Empty;
    private float localCheck;
    private Coroutine syncing;

    public static bool BlocksInput
    {
        get
        {
            if (instance == null)
            {
                return false;
            }
            foreach (ClientScript script in instance.scripts)
            {
                if (!script.Stopped && script.Blocking)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public static bool WantsCursor
    {
        get
        {
            if (instance == null)
            {
                return false;
            }
            foreach (ClientScript script in instance.scripts)
            {
                if (!script.Stopped && script.CursorShown)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public static bool IsConsumed(KeyCode code)
    {
        if (instance == null || !keyNames.TryGetValue(code, out string name))
        {
            return false;
        }
        name = name.ToLowerInvariant();
        foreach (ClientScript script in instance.scripts)
        {
            if (!script.Stopped && script.Consumed.Contains(name))
            {
                return true;
            }
        }
        return false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (instance != null)
        {
            return;
        }
        GameObject host = new GameObject("ClientScripts");
        DontDestroyOnLoad(host);
        instance = host.AddComponent<ClientScripts>();
    }

    public static void Connect(string sessionUrl)
    {
        Create();
        instance.Locate(sessionUrl);
    }

    public static void Log(string text)
    {
        Debug.Log("[scripts] " + text);
    }

    public static bool Send(string name, byte[] data)
    {
        if (instance == null || string.IsNullOrEmpty(instance.root))
        {
            return false;
        }
        instance.outgoing.Add(new KeyValuePair<string, byte[]>(name, data));
        return true;
    }

    public static string File(string id, out byte[] body)
    {
        body = null;
        if (instance == null || string.IsNullOrEmpty(instance.root))
        {
            return "failed";
        }
        if (instance.downloads.TryGetValue(id, out body))
        {
            return "ready";
        }
        if (instance.downloadStates.TryGetValue(id, out string state))
        {
            return state;
        }
        instance.downloadStates[id] = "loading";
        instance.StartCoroutine(instance.Download(id));
        return "loading";
    }

    private void Locate(string url)
    {
        int session = url.IndexOf("/session", StringComparison.Ordinal);
        if (session < 0 || !url.StartsWith("http", StringComparison.Ordinal))
        {
            return;
        }
        root = url.Substring(0, session);
        key = Parameter(url, "key");
        foreach (char c in key)
        {
            if (!IsAsciiLetterOrDigit(c) && c != '-' && c != '_')
            {
                key = string.Empty;
                break;
            }
        }
        if (syncing != null)
        {
            StopCoroutine(syncing);
        }
        syncing = StartCoroutine(Syncing());
    }

    private void Update()
    {
        bool playing = MVGameControllerBase.JoinState == MVJoinState.Playing;
        if (playing && !worldReady)
        {
            worldReady = true;
            Emit("world");
        }
        else if (!playing)
        {
            worldReady = false;
        }
        foreach (KeyValuePair<KeyCode, string> pair in keyNames)
        {
            if (Input.GetKeyDown(pair.Key))
            {
                Emit("key", DynArg(pair.Value), DynArg(true));
            }
            else if (Input.GetKeyUp(pair.Key))
            {
                Emit("key", DynArg(pair.Value), DynArg(false));
            }
        }
        float wheel = Input.mouseScrollDelta.y;
        if (wheel != 0f)
        {
            Emit("wheel", DynArg(wheel));
        }
        float dt = Time.unscaledDeltaTime;
        for (int i = 0; i < scripts.Count; i++)
        {
            scripts[i].Update(dt);
        }
        if (WantsCursor && Cursor.lockState != CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        localCheck -= dt;
        if (localCheck <= 0f)
        {
            localCheck = LocalInterval;
            CheckLocal();
        }
    }

    private void OnGUI()
    {
        for (int i = 0; i < scripts.Count; i++)
        {
            scripts[i].Draw();
        }
    }

    public static bool IsDown(string name)
    {
        foreach (KeyValuePair<KeyCode, string> pair in keyNames)
        {
            if (string.Equals(pair.Value, name, StringComparison.OrdinalIgnoreCase))
            {
                return Input.GetKey(pair.Key);
            }
        }
        return false;
    }

    private static MoonSharp.Interpreter.DynValue DynArg(object value)
    {
        return MoonSharp.Interpreter.DynValue.FromObject(null, value);
    }

    private void Emit(string name, params MoonSharp.Interpreter.DynValue[] args)
    {
        for (int i = 0; i < scripts.Count; i++)
        {
            scripts[i].Dispatch(name, args);
        }
    }

    private void Run(string name, Dictionary<string, byte[]> files, bool remote)
    {
        ClientScript script = scripts.Find(s => s.Name == name);
        if (script == null)
        {
            script = new ClientScript(name, files, remote);
            scripts.Add(script);
            Log("[" + name + "] started");
        }
        else
        {
            script.Replace(files);
            Log("[" + name + "] reloading");
        }
        script.Start();
        if (worldReady)
        {
            script.Dispatch("world");
        }
    }

    private void Remove(ClientScript script)
    {
        Log("[" + script.Name + "] removed");
        script.Stop();
        scripts.Remove(script);
    }

    private void CheckLocal()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            return;
        }
        string folder = Path.Combine(Application.persistentDataPath, "scripts");
        if (!Directory.Exists(folder))
        {
            return;
        }
        HashSet<string> found = new HashSet<string>();
        foreach (string directory in Directory.GetDirectories(folder))
        {
            string name = Path.GetFileName(directory);
            if (!ValidName(name) || !System.IO.File.Exists(Path.Combine(directory, "main.lua")))
            {
                continue;
            }
            found.Add(name);
            long stamp = 0;
            Dictionary<string, byte[]> files = new Dictionary<string, byte[]>();
            int total = 0;
            foreach (string path in Directory.GetFiles(directory, "*", SearchOption.AllDirectories))
            {
                string relative = path.Substring(directory.Length + 1).Replace('\\', '/');
                if (!ValidPath(relative) || files.Count >= FileCount)
                {
                    continue;
                }
                FileInfo info = new FileInfo(path);
                if (info.Length > FileLimit || total + info.Length > TotalLimit)
                {
                    continue;
                }
                total += (int)info.Length;
                stamp = Math.Max(stamp, info.LastWriteTimeUtc.Ticks) + info.Length;
                files[relative] = null;
            }
            if (localStamps.TryGetValue(name, out long known) && known == stamp)
            {
                continue;
            }
            localStamps[name] = stamp;
            foreach (string relative in new List<string>(files.Keys))
            {
                files[relative] = System.IO.File.ReadAllBytes(Path.Combine(directory, relative));
            }
            Run(name, files, remote: false);
        }
        foreach (ClientScript script in scripts.ToArray())
        {
            if (!script.Remote && !found.Contains(script.Name))
            {
                localStamps.Remove(script.Name);
                Remove(script);
            }
        }
    }

    private IEnumerator Syncing()
    {
        while (true)
        {
            yield return Sync();
            yield return new WaitForSecondsRealtime(SyncInterval);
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
        Dictionary<string, List<Entry>> manifest = Parse(text);
        if (manifest.Count > 0 && !conversing)
        {
            conversing = true;
            StartCoroutine(Sending());
            StartCoroutine(Polling());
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
            if (signatures.TryGetValue(script.Key, out string known) && known == signature.ToString())
            {
                continue;
            }
            Dictionary<string, byte[]> files = new Dictionary<string, byte[]>();
            bool fetched = true;
            foreach (Entry entry in script.Value)
            {
                if (!store.TryGetValue(entry.hash, out byte[] body))
                {
                    using (UnityWebRequest request = UnityWebRequest.Get(root + "/api/scripts/" + entry.hash))
                    {
                        request.timeout = 30;
                        yield return request.SendWebRequest();
                        body = request.result == UnityWebRequest.Result.Success ? request.downloadHandler.data : null;
                    }
                    if (body == null || body.Length > FileLimit || Sha256(body) != entry.hash)
                    {
                        fetched = false;
                        break;
                    }
                    store[entry.hash] = body;
                }
                files[entry.path] = body;
            }
            if (!fetched)
            {
                Log("could not fetch the script " + script.Key + " from " + root);
                continue;
            }
            signatures[script.Key] = signature.ToString();
            Run(script.Key, files, remote: true);
        }
        foreach (ClientScript script in scripts.ToArray())
        {
            if (script.Remote && !manifest.ContainsKey(script.Name))
            {
                signatures.Remove(script.Name);
                Remove(script);
            }
        }
        foreach (string hash in new List<string>(store.Keys))
        {
            if (!kept.Contains(hash))
            {
                store.Remove(hash);
            }
        }
        string joined = string.Join(", ", names);
        if (joined != announced)
        {
            announced = joined;
            if (joined.Length > 0)
            {
                Log("scripts from " + root + ": " + joined);
            }
        }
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
            List<KeyValuePair<string, byte[]>> messages = null;
            using (UnityWebRequest request = UnityWebRequest.Get(root + "/api/scripts/poll?key=" + key))
            {
                request.timeout = 35;
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    messages = Unpack(request.downloadHandler.data);
                }
            }
            if (messages == null)
            {
                yield return new WaitForSecondsRealtime(5f);
                continue;
            }
            foreach (KeyValuePair<string, byte[]> message in messages)
            {
                Emit("message", DynArg(message.Key), MoonSharp.Interpreter.DynValue.NewString(Encoding.UTF8.GetString(message.Value)));
            }
        }
    }

    private IEnumerator Download(string id)
    {
        byte[] body = null;
        using (UnityWebRequest request = UnityWebRequest.Get(root + "/api/scripts/" + id + "?key=" + key))
        {
            request.timeout = 60;
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                body = request.downloadHandler.data;
            }
        }
        if (body != null && body.Length <= FileLimit && Sha256(body) == id)
        {
            downloads[id] = body;
            downloadStates.Remove(id);
        }
        else
        {
            downloadStates[id] = "failed";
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
            if (head.Length != 2 || !int.TryParse(head[1], out int size) || size < 0 || end + 1 + size > body.Length)
            {
                break;
            }
            byte[] data = new byte[size];
            Array.Copy(body, end + 1, data, 0, size);
            messages.Add(new KeyValuePair<string, byte[]>(head[0], data));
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

    private static bool ValidName(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length > 64 || name[0] == '.')
        {
            return false;
        }
        foreach (char c in name)
        {
            if (!IsAsciiLetterOrDigit(c) && c != '-' && c != '_' && c != '.')
            {
                return false;
            }
        }
        return true;
    }

    private static bool ValidPath(string path)
    {
        if (string.IsNullOrEmpty(path) || path.Length > 200 || path.StartsWith("/") || path.Contains(".."))
        {
            return false;
        }
        foreach (string part in path.Split('/'))
        {
            if (!ValidName(part))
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

    private static Dictionary<KeyCode, string> KeyNames()
    {
        Dictionary<KeyCode, string> names = new Dictionary<KeyCode, string>();
        for (KeyCode code = KeyCode.A; code <= KeyCode.Z; code++)
        {
            names[code] = code.ToString();
        }
        for (int i = 0; i <= 9; i++)
        {
            names[KeyCode.Alpha0 + i] = i.ToString();
        }
        for (int i = 0; i < 15; i++)
        {
            names[KeyCode.F1 + i] = "F" + (i + 1);
        }
        names[KeyCode.Space] = "Space";
        names[KeyCode.Return] = "Enter";
        names[KeyCode.Escape] = "Escape";
        names[KeyCode.Tab] = "Tab";
        names[KeyCode.Backspace] = "Backspace";
        names[KeyCode.LeftShift] = "Shift";
        names[KeyCode.LeftControl] = "Control";
        names[KeyCode.LeftAlt] = "Alt";
        names[KeyCode.LeftArrow] = "Left";
        names[KeyCode.RightArrow] = "Right";
        names[KeyCode.UpArrow] = "Up";
        names[KeyCode.DownArrow] = "Down";
        names[KeyCode.Delete] = "Delete";
        names[KeyCode.Insert] = "Insert";
        names[KeyCode.Home] = "Home";
        names[KeyCode.End] = "End";
        names[KeyCode.PageUp] = "PageUp";
        names[KeyCode.PageDown] = "PageDown";
        names[KeyCode.Mouse0] = "MouseLeft";
        names[KeyCode.Mouse1] = "MouseRight";
        names[KeyCode.Mouse2] = "MouseMiddle";
        return names;
    }
}
