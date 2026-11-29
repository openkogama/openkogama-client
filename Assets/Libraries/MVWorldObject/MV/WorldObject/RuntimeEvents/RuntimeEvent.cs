using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;
using MV.WorldObject;

namespace MV.WorldObject.RuntimeEvents
{
    public abstract class RuntimeEvent
    {
        protected IntVector position;

        public RuntimeEventType RuntimeEventType { get; protected set; }
        public abstract byte[] Data { get; }
        public IntVector Position { get => default; }

        protected RuntimeEvent() { }

        public static RuntimeEventObjectType GetRuntimeEventObjectType(RuntimeEventType runtimeEventType) { return default; }
        public static RuntimeEvent Create(BytePacker bytePacker) { return default; }
        private static RuntimeEvent Create(RuntimeEventType runtimeEventType, BytePacker bytePacker) { return default; }
    }
}
