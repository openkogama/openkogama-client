using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.GamePassSystem.GamePassProgressionDataObject
{
    public class GamePassProgressionDataObjectShared
    {
        public XPTierRewards xpTierRewards;

        public class XPTierRewards
        {
            public Dictionary<GamePassTier, int> xpTierRewards;

            public XPTierRewards() { }

            public override string ToString() { return default; }
        }

        public GamePassProgressionDataObjectShared() { }
        public GamePassProgressionDataObjectShared(XPTierRewards xpTierRewards) { }

        public override string ToString() { return default; }
    }
}
