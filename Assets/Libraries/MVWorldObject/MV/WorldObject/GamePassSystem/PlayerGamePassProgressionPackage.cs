using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.GamePassSystem
{
    public class PlayerGamePassProgressionPackage
    {
        public PlayerPlanetData playerPlanetData;
        public PlayerTierStateCalculator playerTierStateCalculator;

        public PlayerGamePassProgressionPackage() { }

        public override string ToString()
        {
            return $"playerPlanetData {playerPlanetData}.\nplayerTierStateCalculator {playerTierStateCalculator}.\n";
        }
    }
}
