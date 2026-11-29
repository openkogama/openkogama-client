using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;
using MV.WorldObject;

namespace MV.WorldObject.RuntimeEvents
{
    public class SingleCubeFineGrainedEvent : RuntimeEvent
    {
        private readonly byte material;

        public byte Material { get => default; }
        public override byte[] Data { get => default; }

        public SingleCubeFineGrainedEvent(IntVector position, byte material) { }
        public SingleCubeFineGrainedEvent(IntVector position) { }
        public SingleCubeFineGrainedEvent(RuntimeEventType runtimeEventType, BytePacker bp) { }

        public void OverrideRuntimeType(RuntimeEventType runtimeEventType) { }
        public override string ToString() { return default; }
    }
}
