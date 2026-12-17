using System;
using System.Collections.Generic;
using System.Globalization;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ClientScriptApi
{
    private const int MessageLimit = 64 << 10;
    private static readonly Dictionary<string, GameObject> elements = new Dictionary<string, GameObject>();

    public static void Register(ClientScript script, Script lua)
    {
        ClientScriptUi ui = script.Ui;
        Table draw = Library(lua, "draw");
        Set(draw, "rect", args => { ui.Rect(Coordinate(args, 0, "rect"), Coordinate(args, 1, "rect"), Coordinate(args, 2, "rect"), Coordinate(args, 3, "rect"), Color(args, 4, UnityEngine.Color.white), Option(args, 5, "rounding", 0f), Option(args, 5, "thickness", 0f)); return DynValue.Nil; });
        Set(draw, "line", args => { ui.Line(Coordinate(args, 0, "line"), Coordinate(args, 1, "line"), Coordinate(args, 2, "line"), Coordinate(args, 3, "line"), Color(args, 4, UnityEngine.Color.white), Number(args, 5, 1f)); return DynValue.Nil; });
        Set(draw, "circle", args => { ui.Circle(Coordinate(args, 0, "circle"), Coordinate(args, 1, "circle"), Coordinate(args, 2, "circle"), Color(args, 3, UnityEngine.Color.white), Option(args, 4, "thickness", 0f)); return DynValue.Nil; });
        Set(draw, "text", args =>
        {
            ui.Text(args.AsStringUsingMeta(null, 0, "text"), Coordinate(args, 1, "text"), Coordinate(args, 2, "text"), Option(args, 3, "size", ClientScriptUi.TextSize), OptionColor(args, 3, "color", UnityEngine.Color.white), OptionText(args, 3, "align"), OptionText(args, 3, "font"), OptionFlag(args, 3, "shadow", true));
            return DynValue.Nil;
        });
        Set(draw, "measure", args =>
        {
            Vector2 size = ui.Measure(args.AsStringUsingMeta(null, 0, "measure"), Number(args, 1, ClientScriptUi.TextSize), args.Count > 2 && args[2].Type == DataType.String ? args[2].String : string.Empty);
            return DynValue.NewTuple(DynValue.NewNumber(size.x), DynValue.NewNumber(size.y));
        });
        Set(draw, "image", args =>
        {
            ui.Image(args.AsType(0, "image", DataType.String).String, Coordinate(args, 1, "image"), Coordinate(args, 2, "image"), Number(args, 3, -1f), Number(args, 4, -1f), OptionColor(args, 5, "color", UnityEngine.Color.white));
            return DynValue.Nil;
        });
        Set(draw, "poly", args =>
        {
            ui.Poly(Points(args.AsType(0, "poly", DataType.Table).Table), Color(args, 1, UnityEngine.Color.white), Option(args, 2, "thickness", 0f), OptionFlag(args, 2, "closed", true));
            return DynValue.Nil;
        });
        Set(draw, "polys", args =>
        {
            Table list = args.AsType(0, "polys", DataType.Table).Table;
            bool shared = args[1].Type != DataType.Table;
            Color color = shared ? Color(args, 1, UnityEngine.Color.white) : UnityEngine.Color.white;
            for (int i = 1; i <= list.Length; i++)
            {
                DynValue points = list.Get(i);
                if (points.Type != DataType.Table)
                {
                    continue;
                }
                Color each = shared ? color : ParseColor(args[1].Table.Get(i), UnityEngine.Color.white, 2);
                ui.Poly(Points(points.Table), each, Option(args, 2, "thickness", 0f), true);
            }
            return DynValue.Nil;
        });

        Table uiTable = Library(lua, "ui");
        Set(uiTable, "window", args =>
        {
            string title = args.AsType(0, "window", DataType.String).String;
            DynValue function = args.AsType(1, "window", DataType.Function);
            return DynValue.NewBoolean(ui.Window(title, function, OptionNumber(args, 2, "x"), OptionNumber(args, 2, "y"), Option(args, 2, "width", 0f), Option(args, 2, "height", 0f), OptionFlag(args, 2, "fixed", false), OptionFlag(args, 2, "title", true), OptionFlag(args, 2, "autosize", false)));
        });
        Set(uiTable, "style", args => DynValue.Nil);
        Set(uiTable, "with", args =>
        {
            DynValue function = args.AsType(1, "with", DataType.Function);
            return script.Lua.Call(function);
        });
        Set(uiTable, "text", args => { ui.Label(args.AsStringUsingMeta(null, 0, "text"), OptionColor(args, 1, "color", new Color(0, 0, 0, 0)), OptionFlag(args, 1, "wrap", false)); return DynValue.Nil; });
        Set(uiTable, "button", args => DynValue.NewBoolean(ui.Button(args.AsType(0, "button", DataType.String).String, Option(args, 1, "width", 0f), Option(args, 1, "height", 0f))));
        Set(uiTable, "checkbox", args =>
        {
            bool value = args[1].CastToBool();
            bool now = ui.Checkbox(args.AsType(0, "checkbox", DataType.String).String, value);
            return DynValue.NewTuple(DynValue.NewBoolean(now), DynValue.NewBoolean(now != value));
        });
        Set(uiTable, "slider", args =>
        {
            string label = args.AsType(0, "slider", DataType.String).String;
            double value = args.AsType(1, "slider", DataType.Number).Number;
            double low = args.AsType(2, "slider", DataType.Number).Number;
            double high = args.AsType(3, "slider", DataType.Number).Number;
            bool whole = value == Math.Floor(value) && low == Math.Floor(low) && high == Math.Floor(high);
            double now = ui.Slider(label, value, low, high, whole);
            return DynValue.NewTuple(DynValue.NewNumber(now), DynValue.NewBoolean(now != value));
        });
        Set(uiTable, "input", args =>
        {
            string text = args.Count > 1 && args[1].Type == DataType.String ? args[1].String : string.Empty;
            string now = ui.Input(args.AsType(0, "input", DataType.String).String, text);
            return DynValue.NewTuple(DynValue.NewString(now), DynValue.NewBoolean(now != text));
        });
        Set(uiTable, "progress", args => { ui.Progress(Mathf.Clamp01((float)args.AsType(0, "progress", DataType.Number).Number), args.Count > 1 && args[1].Type == DataType.String ? args[1].String : null); return DynValue.Nil; });
        Set(uiTable, "image", args => { ui.LayoutImage(args.AsType(0, "image", DataType.String).String, Number(args, 1, -1f), Number(args, 2, -1f)); return DynValue.Nil; });
        Set(uiTable, "separator", args => { ui.Separator(); return DynValue.Nil; });
        Set(uiTable, "sameline", args => { ui.SameLine(); return DynValue.Nil; });
        Set(uiTable, "spacing", args => { ui.Spacing(); return DynValue.Nil; });

        Table screen = Library(lua, "screen");
        Set(screen, "size", args => DynValue.NewTuple(DynValue.NewNumber(Screen.width), DynValue.NewNumber(Screen.height)));

        Table input = Library(lua, "input");
        Set(input, "down", args => DynValue.NewBoolean(ClientScripts.IsDown(args.AsType(0, "down", DataType.String).String)));
        Set(input, "mouse", args =>
        {
            Vector3 at = Input.mousePosition;
            return DynValue.NewTuple(DynValue.NewNumber(Mathf.Round(at.x)), DynValue.NewNumber(Mathf.Round(Screen.height - at.y)));
        });
        Set(input, "locked", args => DynValue.NewBoolean(Cursor.lockState == CursorLockMode.Locked));
        Set(input, "block", args => { script.Blocking = args[0].CastToBool(); return DynValue.Nil; });
        Set(input, "cursor", args => { script.CursorShown = args[0].CastToBool(); return DynValue.Nil; });
        Set(input, "wheel", args => DynValue.NewNumber(Input.mouseScrollDelta.y));
        Set(input, "consume", args =>
        {
            string name = args.AsType(0, "consume", DataType.String).String.ToLowerInvariant();
            bool on = args.Count < 2 || args[1].IsNil() || args[1].CastToBool();
            if (on)
            {
                script.Consumed.Add(name);
            }
            else
            {
                script.Consumed.Remove(name);
            }
            return DynValue.Nil;
        });

        Table player = Library(lua, "player");
        Set(player, "position", args => Vector(PlayerPosition()));
        Set(player, "name", args =>
        {
            string name = PlayerName();
            return string.IsNullOrEmpty(name) ? DynValue.Nil : DynValue.NewString(name);
        });

        Table camera = Library(lua, "camera");
        Set(camera, "position", args =>
        {
            Camera main = Camera.main;
            return main == null ? DynValue.Nil : Vector(main.transform.position);
        });

        Table server = Library(lua, "server");
        Set(server, "send", args =>
        {
            string name = args.AsType(0, "send", DataType.String).String;
            string data = args.Count > 1 && args[1].Type == DataType.String ? args[1].String : string.Empty;
            if (name.Length == 0 || name.Length > 64 || !ValidMessageName(name))
            {
                throw new ScriptRuntimeException("bad argument #1 to 'send' (names are 1 to 64 letters, digits and _ . : -)");
            }
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(data);
            if (bytes.Length > MessageLimit)
            {
                throw new ScriptRuntimeException("bad argument #2 to 'send' (messages carry up to 64 KB)");
            }
            return DynValue.NewBoolean(ClientScripts.Send(name, bytes));
        });
        Set(server, "file", args =>
        {
            string state = ClientScripts.File(args.AsType(0, "file", DataType.String).String, out byte[] body);
            if (body == null)
            {
                return DynValue.NewString(state);
            }
            return DynValue.NewTuple(DynValue.NewString(state), DynValue.NewString(System.Text.Encoding.UTF8.GetString(body)));
        });

        Table hud = Library(lua, "hud");
        Set(hud, "hide", args => DynValue.NewBoolean(SetElement(args, false)));
        Set(hud, "show", args => DynValue.NewBoolean(SetElement(args, true)));
        Set(hud, "shown", args =>
        {
            GameObject element = Element(args);
            return element == null ? DynValue.Nil : DynValue.NewBoolean(element.activeSelf);
        });
        Set(hud, "active", args =>
        {
            GameObject element = Element(args);
            return element == null ? DynValue.Nil : DynValue.NewBoolean(element.activeInHierarchy);
        });
        Set(hud, "list", args =>
        {
            Table names = new Table(lua);
            if (args.Count == 0 || args[0].IsNil())
            {
                foreach (GameObject top in SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    names.Append(DynValue.NewString(top.name));
                }
                return DynValue.NewTable(names);
            }
            GameObject element = Element(args);
            if (element == null)
            {
                return DynValue.Nil;
            }
            foreach (Transform child in element.transform)
            {
                names.Append(DynValue.NewString(child.name));
            }
            return DynValue.NewTable(names);
        });

        lua.Globals["rgb"] = DynValue.NewCallback((context, args) =>
        {
            long r = Channel(args, 0, 0), g = Channel(args, 1, 0), b = Channel(args, 2, 0), a = Channel(args, 3, 255);
            return DynValue.NewNumber((r << 24) | (g << 16) | (b << 8) | a);
        });
    }

    private static Table Library(Script lua, string name)
    {
        Table table = new Table(lua);
        lua.Globals[name] = table;
        return table;
    }

    private static void Set(Table table, string name, Func<CallbackArguments, DynValue> function)
    {
        table[name] = DynValue.NewCallback((context, args) => function(args), name);
    }

    private static long Channel(CallbackArguments args, int index, double fallback)
    {
        double value = args[index].IsNil() ? fallback : args.AsType(index, "rgb", DataType.Number).Number;
        return (long)Math.Round(Math.Max(0, Math.Min(255, value)));
    }

    private static float Coordinate(CallbackArguments args, int index, string name)
    {
        return (float)args.AsType(index, name, DataType.Number).Number;
    }

    private static float Number(CallbackArguments args, int index, float fallback)
    {
        DynValue value = args[index];
        return value.Type == DataType.Number ? (float)value.Number : fallback;
    }

    private static DynValue Field(CallbackArguments args, int index, string name)
    {
        DynValue options = args[index];
        return options.Type == DataType.Table ? options.Table.Get(name) : DynValue.Nil;
    }

    private static float Option(CallbackArguments args, int index, string name, float fallback)
    {
        DynValue value = Field(args, index, name);
        return value.Type == DataType.Number ? (float)value.Number : fallback;
    }

    private static float? OptionNumber(CallbackArguments args, int index, string name)
    {
        DynValue value = Field(args, index, name);
        return value.Type == DataType.Number ? (float)value.Number : (float?)null;
    }

    private static string OptionText(CallbackArguments args, int index, string name)
    {
        DynValue value = Field(args, index, name);
        return value.Type == DataType.String ? value.String : string.Empty;
    }

    private static bool OptionFlag(CallbackArguments args, int index, string name, bool fallback)
    {
        DynValue value = Field(args, index, name);
        return value.IsNil() ? fallback : value.CastToBool();
    }

    private static Color OptionColor(CallbackArguments args, int index, string name, Color fallback)
    {
        return ParseColor(Field(args, index, name), fallback, index + 1);
    }

    private static Color Color(CallbackArguments args, int index, Color fallback)
    {
        return ParseColor(args[index], fallback, index + 1);
    }

    public static Color ParseColor(DynValue value, Color fallback, int position)
    {
        if (value.IsNil() || value.IsVoid())
        {
            return fallback;
        }
        uint packed;
        if (value.Type == DataType.Number)
        {
            packed = (uint)(long)value.Number;
        }
        else if (value.Type == DataType.String && value.String.StartsWith("#") && (value.String.Length == 7 || value.String.Length == 9) && uint.TryParse(value.String.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out packed))
        {
            if (value.String.Length == 7)
            {
                packed = (packed << 8) | 0xff;
            }
        }
        else
        {
            throw new ScriptRuntimeException("bad argument #" + position + " (expected a color like \"#ff8800\", \"#ff880080\" or rgb(255, 136, 0))");
        }
        return new Color32((byte)(packed >> 24), (byte)(packed >> 16), (byte)(packed >> 8), (byte)packed);
    }

    private static List<Vector2> Points(Table table)
    {
        List<Vector2> points = new List<Vector2>();
        for (int i = 1; i + 1 <= table.Length; i += 2)
        {
            DynValue x = table.Get(i), y = table.Get(i + 1);
            if (x.Type != DataType.Number || y.Type != DataType.Number)
            {
                throw new ScriptRuntimeException("points are numbers x1, y1, x2, y2, ...");
            }
            points.Add(new Vector2((float)x.Number, (float)y.Number));
        }
        return points;
    }

    private static DynValue Vector(Vector3? value)
    {
        if (!value.HasValue)
        {
            return DynValue.Nil;
        }
        Vector3 v = value.Value;
        return DynValue.NewTuple(DynValue.NewNumber(v.x), DynValue.NewNumber(v.y), DynValue.NewNumber(v.z));
    }

    private static Vector3? PlayerPosition()
    {
        try
        {
            MVLocalPlayer local = MVGameControllerBase.LocalPlayer;
            MVWorldObjectClient avatar = local == null ? null : MVGameControllerBase.WOCM.GetWorldObjectClient(local.WoId);
            if (avatar == null || avatar.GameObject == null)
            {
                return null;
            }
            return avatar.GameObject.transform.position;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static string PlayerName()
    {
        try
        {
            return MVGameControllerBase.LocalPlayer?.UserProfileData?.UserName;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static bool ValidMessageName(string name)
    {
        foreach (char c in name)
        {
            if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || "_.:-".IndexOf(c) >= 0))
            {
                return false;
            }
        }
        return true;
    }

    private static GameObject Element(CallbackArguments args)
    {
        string path = args.AsType(0, "hud", DataType.String).String.Trim('/');
        if (elements.TryGetValue(path, out GameObject cached) && cached != null)
        {
            return cached;
        }
        GameObject found = GameObject.Find("/" + path);
        if (found == null)
        {
            int slash = path.IndexOf('/');
            string top = slash < 0 ? path : path.Substring(0, slash);
            for (int i = 0; i < SceneManager.sceneCount && found == null; i++)
            {
                foreach (GameObject root in SceneManager.GetSceneAt(i).GetRootGameObjects())
                {
                    if (root.name != top)
                    {
                        continue;
                    }
                    Transform child = slash < 0 ? root.transform : root.transform.Find(path.Substring(slash + 1));
                    if (child != null)
                    {
                        found = child.gameObject;
                        break;
                    }
                }
            }
        }
        if (found != null)
        {
            elements[path] = found;
        }
        return found;
    }

    private static bool SetElement(CallbackArguments args, bool active)
    {
        GameObject element = Element(args);
        if (element == null)
        {
            return false;
        }
        element.SetActive(active);
        return true;
    }
}
