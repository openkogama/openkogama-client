using System;
using System.Collections.Generic;
using System.Text;
using MoonSharp.Interpreter;

public class ClientScript
{
    private const int Budget = 2000000;
    private const int TimerLimit = 256;
    private const CoreModules Modules = CoreModules.Basic | CoreModules.GlobalConsts | CoreModules.TableIterators | CoreModules.Metatables | CoreModules.ErrorHandling | CoreModules.String | CoreModules.Table | CoreModules.Math | CoreModules.Bit32 | CoreModules.Coroutine | CoreModules.OS_Time;

    private class Timer
    {
        public int id;
        public double at;
        public double every;
        public DynValue function;
    }

    private readonly Dictionary<string, List<DynValue>> handlers = new Dictionary<string, List<DynValue>>();
    private readonly Dictionary<string, DynValue> modules = new Dictionary<string, DynValue>();
    private readonly List<Timer> timers = new List<Timer>();
    private int nextTimer;
    private Script lua;

    public string Name { get; }
    public bool Remote { get; }
    public Dictionary<string, byte[]> Files { get; private set; }
    public bool Stopped { get; private set; } = true;
    public double Clock { get; private set; }
    public bool Blocking { get; set; }
    public bool CursorShown { get; set; }
    public HashSet<string> Consumed { get; } = new HashSet<string>();
    public ClientScriptUi Ui { get; }
    public Script Lua => lua;

    public ClientScript(string name, Dictionary<string, byte[]> files, bool remote)
    {
        Name = name;
        Files = files;
        Remote = remote;
        Ui = new ClientScriptUi(this);
    }

    public void Replace(Dictionary<string, byte[]> files)
    {
        Files = files;
    }

    public void Start()
    {
        Stop();
        Stopped = false;
        Clock = 0;
        lua = new Script(Modules);
        Table globals = lua.Globals;
        globals["print"] = DynValue.NewCallback((context, args) =>
        {
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < args.Count; i++)
            {
                if (i > 0)
                {
                    text.Append('\t');
                }
                text.Append(args.AsStringUsingMeta(context, i, "print"));
            }
            ClientScripts.Log("[" + Name + "] " + text);
            return DynValue.Nil;
        });
        globals["load"] = DynValue.NewCallback((context, args) =>
        {
            string text = args.AsType(0, "load", DataType.String).String;
            string chunk = args.Count > 1 && args[1].Type == DataType.String ? args[1].String : "=load";
            try
            {
                return lua.LoadString(text, null, chunk);
            }
            catch (SyntaxErrorException e)
            {
                return DynValue.NewTuple(DynValue.Nil, DynValue.NewString(e.DecoratedMessage ?? e.Message));
            }
        });
        globals["require"] = DynValue.NewCallback((context, args) => Require(args.AsType(0, "require", DataType.String).String));
        globals["on"] = DynValue.NewCallback((context, args) =>
        {
            string name = args.AsType(0, "on", DataType.String).String;
            DynValue function = args.AsType(1, "on", DataType.Function);
            if (!handlers.TryGetValue(name, out List<DynValue> list))
            {
                list = handlers[name] = new List<DynValue>();
            }
            list.Add(function);
            return DynValue.Nil;
        });
        globals["off"] = DynValue.NewCallback((context, args) =>
        {
            string name = args.AsType(0, "off", DataType.String).String;
            if (!handlers.TryGetValue(name, out List<DynValue> list))
            {
                return DynValue.Nil;
            }
            if (args.Count < 2 || args[1].IsNil())
            {
                list.Clear();
            }
            else
            {
                Closure function = args.AsType(1, "off", DataType.Function).Function;
                list.RemoveAll(h => ReferenceEquals(h.Function, function));
            }
            return DynValue.Nil;
        });
        globals["after"] = DynValue.NewCallback((context, args) => AddTimer(args, repeat: false));
        globals["every"] = DynValue.NewCallback((context, args) => AddTimer(args, repeat: true));
        globals["cancel"] = DynValue.NewCallback((context, args) =>
        {
            int id = (int)args.AsType(0, "cancel", DataType.Number).Number;
            timers.RemoveAll(t => t.id == id);
            return DynValue.Nil;
        });
        globals["dofile"] = DynValue.Nil;
        globals["loadfile"] = DynValue.Nil;
        globals["loadstring"] = DynValue.Nil;
        ClientScriptApi.Register(this, lua);
        if (!Files.TryGetValue("main.lua", out byte[] main))
        {
            Fail("main.lua is missing");
            return;
        }
        Protected(() => Invoke(lua.LoadString(Encoding.UTF8.GetString(main), null, Name + "/main.lua")));
    }

    public void Stop()
    {
        Stopped = true;
        handlers.Clear();
        modules.Clear();
        timers.Clear();
        Consumed.Clear();
        Blocking = false;
        CursorShown = false;
        Ui.Reset();
        lua = null;
    }

    public void Fail(string message)
    {
        ClientScripts.Log("[" + Name + "] " + message);
        Stop();
    }

    public void Update(float dt)
    {
        if (Stopped)
        {
            return;
        }
        Clock += dt;
        if (timers.Count > 0)
        {
            foreach (Timer timer in timers.ToArray())
            {
                if (Stopped)
                {
                    return;
                }
                if (timer.at > Clock || !timers.Contains(timer))
                {
                    continue;
                }
                if (timer.every > 0)
                {
                    timer.at = Math.Max(timer.at + timer.every, Clock);
                }
                else
                {
                    timers.Remove(timer);
                }
                Protected(() => Invoke(timer.function));
            }
        }
        Dispatch("update", DynValue.NewNumber(dt));
    }

    public void Draw()
    {
        if (Stopped || !handlers.ContainsKey("draw"))
        {
            return;
        }
        ClientScriptUi.Current = Ui;
        Ui.BeginDraw();
        try
        {
            Dispatch("draw");
        }
        finally
        {
            Ui.EndDraw();
            ClientScriptUi.Current = null;
        }
    }

    public void Dispatch(string name, params DynValue[] args)
    {
        if (Stopped || !handlers.TryGetValue(name, out List<DynValue> list) || list.Count == 0)
        {
            return;
        }
        foreach (DynValue function in list.ToArray())
        {
            if (Stopped)
            {
                return;
            }
            Protected(() => Invoke(function, args));
        }
    }

    public DynValue Invoke(DynValue function, params DynValue[] args)
    {
        DynValue coroutine = lua.CreateCoroutine(function);
        coroutine.Coroutine.AutoYieldCounter = Budget;
        DynValue result = coroutine.Coroutine.Resume(args);
        if (coroutine.Coroutine.State == CoroutineState.ForceSuspended)
        {
            throw new ScriptRuntimeException("the script ran too long without returning");
        }
        return result;
    }

    public void Protected(Action action)
    {
        try
        {
            action();
        }
        catch (InterpreterException e)
        {
            Fail(e.DecoratedMessage ?? e.Message);
        }
        catch (Exception e)
        {
            Fail(e.Message);
        }
    }

    private DynValue AddTimer(CallbackArguments args, bool repeat)
    {
        string name = repeat ? "every" : "after";
        double seconds = Math.Max(0, args.AsType(0, name, DataType.Number).Number);
        DynValue function = args.AsType(1, name, DataType.Function);
        if (timers.Count >= TimerLimit)
        {
            throw new ScriptRuntimeException("a script can have up to " + TimerLimit + " timers");
        }
        Timer timer = new Timer { id = ++nextTimer, at = Clock + seconds, every = repeat ? Math.Max(seconds, 0.001) : 0, function = function };
        timers.Add(timer);
        return DynValue.NewNumber(timer.id);
    }

    private DynValue Require(string name)
    {
        if (modules.TryGetValue(name, out DynValue loaded))
        {
            return loaded;
        }
        foreach (char c in name)
        {
            if (!char.IsLetterOrDigit(c) && c != '_' && c != '.' && c != '-')
            {
                throw new ScriptRuntimeException("module names are letters, digits and _ . -");
            }
        }
        string path = name.Replace('.', '/') + ".lua";
        if (!Files.TryGetValue(path, out byte[] body))
        {
            throw new ScriptRuntimeException("module " + name + " not found");
        }
        modules[name] = DynValue.True;
        DynValue result = lua.Call(lua.LoadString(Encoding.UTF8.GetString(body), null, Name + "/" + path));
        if (result.IsNil() || result.IsVoid())
        {
            result = DynValue.True;
        }
        modules[name] = result;
        return result;
    }
}
