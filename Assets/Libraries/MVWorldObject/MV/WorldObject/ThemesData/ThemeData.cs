using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.ThemesData
{
    public class ThemeData
    {
        public int id;
        public string themeIdentifier;
        public int priceGold;
        public int levelRequirement;

        public ThemeData() { }
        public ThemeData(int id, string themeIdentifier, int priceGold, int levelRequirement) { }

        public override string ToString() { return default; }
    }
}
