using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.MetaData
{
    public class FirstTimeState
    {
        private BitArray bitArray;

        public byte[] ByteArray { get => default; set { } }

        public FirstTimeState() { }
        public FirstTimeState(FirstTimeState other) { }

        public void SetFirstTimeEvent(FirstTimeEvent firstTimeEvent) { }
        public void OverrideFirstTimeEvent(FirstTimeEvent firstTimeEvent, bool value) { }
        public bool HasFirstTimeEventOccured(FirstTimeEvent firstTimeEvent) { return default; }
        public override string ToString() { return default; }
    }
}
