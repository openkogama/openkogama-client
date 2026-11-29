using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class ObjectLink
    {
        public int id;
        public int objectConnectorWOID;
        public int objectWOID;
        public bool isSet;

        public ObjectLink(int id, int objectConnectorWOID, int objectWOID, bool isSet) { }
        public ObjectLink() { }
    }
}
