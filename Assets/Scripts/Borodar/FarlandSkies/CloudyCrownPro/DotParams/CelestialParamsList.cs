using System;

namespace Borodar.FarlandSkies.CloudyCrownPro.DotParams
{
    [Serializable]
    public class CelestialParamsList : SortedParamsList<Borodar.FarlandSkies.CloudyCrownPro.DotParams.CelestialParam>
    {
        public CelestialParamsList() { }

        public CelestialParam GetParamPerTime(float currentTime) { return default; }
    }
}
