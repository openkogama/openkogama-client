using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public class Hashtable : Dictionary<object, object>
    {
        public new object this[object key] { get => default; set {} }

        public Hashtable(int x) { }

        public override string ToString() { return default; }
    }
}
