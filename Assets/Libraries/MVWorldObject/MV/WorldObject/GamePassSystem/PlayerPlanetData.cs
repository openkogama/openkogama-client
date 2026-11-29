using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;

namespace MV.WorldObject.GamePassSystem
{
    public class PlayerPlanetData
    {
        public int highScoreGamePoints;
        public int rank;
        public int progressionGamePoints;
        public TimeSpan playtime;
        public GamePassTier gamePassTier;
        public PlayerPlanetMetaDataClient playerPlanetMetaData;
        public GamePassTier previewGamePassTier;

        public PlayerPlanetData() { }
        public PlayerPlanetData(int highScoreGamePoints, int progressionGamePoints, TimeSpan playtime, GamePassTier gamePassTier, GamePassTier previewGamePassTier, int rank, PlayerPlanetMetaDataClient playerPlanetMetaData) { }

        public GamePassTier GetGamePassTierWithPreview() { return default; }
        public void UpdateWithPurchase(int deltaGamePoints, GamePassTier gamePassTier) { }
        public override string ToString() { return default; }
    }
}
