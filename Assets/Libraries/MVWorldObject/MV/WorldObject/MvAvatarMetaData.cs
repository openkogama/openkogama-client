using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class MvAvatarMetaData
    {
        public readonly int avatarID;
        public readonly string name;
        public readonly int priceGold;
        public readonly bool isOnMarketPlace;
        public readonly bool canBeSoldOnMarketPlace;

        public MvAvatarMetaData(BytePacker bp) { }

        public override string ToString() { return default; }
    }
}
