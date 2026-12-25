using UnityEngine;
using UnityEngine.EventSystems;

public static class ScriptsInput
{
    public static bool GetKey(KeyCode key)
    {
        return TouchControls.GetKey(key) && !ClientScripts.IsReleased(key, out _) && !ClientScripts.Withholds(key);
    }

    public static bool GetKeyDown(KeyCode key)
    {
        return TouchControls.GetKeyDown(key) && !ClientScripts.Withholds(key);
    }

    public static bool GetKeyUp(KeyCode key)
    {
        return (ClientScripts.IsReleased(key, out bool now) ? now : TouchControls.GetKeyUp(key)) && !ClientScripts.IsConsumed(key);
    }

    public static string InputString => ClientScripts.WithholdsKeyboard ? string.Empty : Input.inputString;

    public static float GetAxis(string name, bool raw)
    {
        bool mouse = name.StartsWith("Mouse");
        bool wheel = name == "Mouse ScrollWheel";
        if (ClientScripts.Blocking || (wheel && ClientScripts.WithholdsMouse) || (!mouse && ClientScripts.WithholdsKeyboard))
        {
            return 0f;
        }
        if (TouchControls.Active)
        {
            return mouse ? TouchControls.Axis(name) : 0f;
        }
        return raw ? Input.GetAxisRaw(name) : Input.GetAxis(name);
    }
}

public class ScriptsPointerInput : BaseInput
{
    private static KeyCode Button(int button)
    {
        return KeyCode.Mouse0 + button;
    }

    public override bool GetMouseButtonDown(int button)
    {
        return !TouchControls.Active && base.GetMouseButtonDown(button) && !ClientScripts.Withholds(Button(button));
    }

    public override bool GetMouseButton(int button)
    {
        return !TouchControls.Active && base.GetMouseButton(button) && !ClientScripts.IsReleased(Button(button), out _) && !ClientScripts.Withholds(Button(button));
    }

    public override bool GetMouseButtonUp(int button)
    {
        return ClientScripts.IsReleased(Button(button), out bool now) ? now : base.GetMouseButtonUp(button);
    }

    public override Vector2 mouseScrollDelta => ClientScripts.WithholdsMouse ? Vector2.zero : base.mouseScrollDelta;

    public override int touchCount => ClientScripts.WithholdsMouse || TouchControls.Active ? 0 : base.touchCount;

    public override float GetAxisRaw(string axisName)
    {
        return ClientScripts.WithholdsKeyboard ? 0f : base.GetAxisRaw(axisName);
    }

    public override bool GetButtonDown(string buttonName)
    {
        return !ClientScripts.WithholdsKeyboard && base.GetButtonDown(buttonName);
    }
}
