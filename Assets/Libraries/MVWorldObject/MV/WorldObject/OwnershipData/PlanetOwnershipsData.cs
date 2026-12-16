using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.OwnershipData
{
    public class PlanetOwnershipsData
    {
        public List<PlanetOwnershipsEntry> planetOwnerships = new List<PlanetOwnershipsEntry>();

        public PlanetOwnershipsData() { }

        public override string ToString() { return default; }
    }
}
