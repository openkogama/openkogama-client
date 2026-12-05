using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.HighlightSystem.HighlightPayloads
{
    public class ProfileHighlightState
    {
        public Dictionary<int, int> slotSeenIdMap = new Dictionary<int, int>();

        public ProfileHighlightState() { }
    }
}
