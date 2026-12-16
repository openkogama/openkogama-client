using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.OwnershipData
{
    public class PlanetOwnershipsEntry
    {
        public int profileID;
        public PlanetOwnershipType planetOwnership;

        public PlanetOwnershipsEntry() { }

        public override string ToString()
        {
            return string.Format("{0}. {1}.", profileID, planetOwnership);
        }
    }
}
