using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class Link
    {
        public int id;
        public int outputWOID;
        public int inputWOID;
        public bool isSet;

        public Link(int id, int outputWOID, int inputWOID, bool isSet) { }
        public Link() { }
    }
}
