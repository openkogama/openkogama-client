using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class DesktopDefaultKeyboardMapping : IKogamaInputMap
{
    protected Dictionary<KogamaControls, KeyCode[]> keyMapping;
    protected ControlBitArray controlDown;

    protected class ControlBitArray
    {
        private BitArray controlDown;

        public bool this[KogamaControls ctrl] { get => default; set {} }

        public ControlBitArray() { }

        public void Reset() { }
    }

    public DesktopDefaultKeyboardMapping() { }

    public void Reset() { }
    private static Dictionary<KogamaControls, KeyCode[]> ModifiedEmbeddedKeyBindings(Dictionary<KogamaControls, KeyCode[]> keyBindings) { return default; }
    public bool GetBooleanControl(KogamaControls control, KeyState keyState) { return default; }
    private bool KeyDown(KogamaControls control) { return default; }
    private bool KeyUp(KogamaControls control) { return default; }
}
