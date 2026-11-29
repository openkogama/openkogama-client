using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.Accessories
{
    public class AccessoryData
    {
        public int aMDID;
        public int sAID;
        public bool iAvlb;
        public bool iNew;
        public bool iFtr;
        public int cost;
        public int dsc;
        public int lvl;
        public string name;
        public AccessoryCategory cat;
        public int pos;
        public string url;
        public bool owns;
        public AccessorySlotType slot;
        public AccessoryTimelimit time;

        public int DiscountedPrice { get => default; }

        public AccessoryData() { }

        public override string ToString() { return default; }
        public bool GetShowInShop() { return default; }
    }
}
