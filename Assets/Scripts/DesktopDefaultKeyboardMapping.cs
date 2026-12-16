using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts.AdIntegration.Web;
using UnityEngine;
using UnityEngine.Events;

public class DesktopDefaultKeyboardMapping : IKogamaInputMap
{
    protected Dictionary<KogamaControls, KeyCode[]> keyMapping;
    protected ControlBitArray controlDown = new ControlBitArray();

    protected class ControlBitArray
    {
        private BitArray controlDown = new BitArray(52);

        public bool this[KogamaControls ctrl]
        {
            get
            {
                return controlDown[(int)ctrl];
            }
            set
            {
                controlDown[(int)ctrl] = value;
            }
        }

        public ControlBitArray() { }

        public void Reset()
        {
            controlDown.SetAll(value: false);
        }
    }

    public DesktopDefaultKeyboardMapping() { }

    public void Reset()
    {
        controlDown.Reset();
    }

    private static Dictionary<KogamaControls, KeyCode[]> ModifiedEmbeddedKeyBindings(Dictionary<KogamaControls, KeyCode[]> keyBindings)
    {
        if (MVGameControllerBase.AdManager is WebAdManager webAdManager && webAdManager.EmbeddedSiteConfig.siteEnum == EmbeddedSite.CrazyGames)
        {
            keyBindings.Remove(KogamaControls.Escape);
            keyBindings[KogamaControls.PauseMenu] = new KeyCode[1] { KeyCode.P };
            keyBindings[KogamaControls.TogglePlayInEditor] = new KeyCode[1] { KeyCode.M };
        }
        return keyBindings;
    }

    public bool GetBooleanControl(KogamaControls control, KeyState keyState)
    {
        bool flag = KeyDown(control);
        if (flag)
        {
            controlDown[control] = true;
        }
        bool result = controlDown[control];
        bool flag2 = KeyUp(control);
        if (flag2)
        {
            controlDown[control] = false;
        }
        switch (keyState)
        {
        case KeyState.Pressed:
            return result;
        case KeyState.Down:
            return flag;
        case KeyState.Up:
            return flag2;
        default:
            Debug.LogError("Unexpected key state.");
            return false;
        }
    }

    private bool KeyDown(KogamaControls control)
    {
        KeyCode[] array = keyMapping[control];
        foreach (KeyCode key in array)
        {
            if (Input.GetKeyDown(key))
            {
                return true;
            }
        }
        return false;
    }

    private bool KeyUp(KogamaControls control)
    {
        bool result = false;
        KeyCode[] array = keyMapping[control];
        foreach (KeyCode key in array)
        {
            bool flag = (controlDown[control] && !Input.GetKey(key)) || Input.GetKeyUp(key);
            if (!flag && controlDown[control])
            {
                return false;
            }
            if (flag)
            {
                result = true;
            }
        }
        return result;
    }
}
