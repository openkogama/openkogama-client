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
        public IntVector Position => position;

        protected RuntimeEvent() { }

        public static RuntimeEventObjectType GetRuntimeEventObjectType(RuntimeEventType runtimeEventType) { return default; }

        public static RuntimeEvent Create(BytePacker bytePacker)
    {
        RuntimeEventType runtimeEventType = (RuntimeEventType)bytePacker.ReadByte();
        return Create(runtimeEventType, bytePacker);
    }

        private static RuntimeEvent Create(RuntimeEventType runtimeEventType, BytePacker bytePacker)
    {
        return GetRuntimeEventObjectType(runtimeEventType) switch
        {
            RuntimeEventObjectType.SingleCube => (RuntimeEvent)new SingleCubeFineGrainedEvent(runtimeEventType, bytePacker), 
            RuntimeEventObjectType.Explosion => new ExplosionEvent(runtimeEventType, bytePacker), 
            _ => null, 
        };
    }
    }
}
