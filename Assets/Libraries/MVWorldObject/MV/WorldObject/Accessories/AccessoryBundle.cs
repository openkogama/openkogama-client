using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.Accessories
{
    public class AccessoryBundle
    {
        public int accessoryBundleID;
        public List<AccessoryBundleItem> accessoryBundleItems;
        public int discount;
        public int level;
        public string name;
        public bool isAvailable;
        public AccessoryTimelimit timelimit;

        public bool IsEmptyBundle { get => default; }
        public bool IsTimeLimited { get => default; }

        public AccessoryBundle() { }

        public bool GetShowInShop() { return default; }
        public override string ToString() { return default; }
    }
}
