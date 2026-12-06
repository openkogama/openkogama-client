using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.AntiCheat
{
    public class AntiCheatData
    {
        public ApplicationDescFactoryBase applicationDescFactoryBase;

        public AntiCheatData(ApplicationDescFactoryBase applicationDescFactoryBase)
        {
            this.applicationDescFactoryBase = applicationDescFactoryBase;
        }
    }
}
