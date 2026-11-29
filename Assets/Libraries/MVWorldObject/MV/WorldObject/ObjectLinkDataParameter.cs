using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public enum ObjectLinkDataParameter : byte
    {
        Id = 0,
        ObjectLinkConnectorWOID = 1,
        ObjectWOID = 2
    }
}
