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

        public override string ToString()
        {
            string text = "";
            for (int i = 0; i < planetOwnerships.Count; i++)
            {
                text += string.Format("{0}. {1}.\n", planetOwnerships[i].profileID, planetOwnerships[i].planetOwnership);
            }
            return text;
        }
    }
}
