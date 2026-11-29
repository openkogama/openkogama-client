using System;

namespace Borodar.FarlandSkies.CloudyCrownPro.DotParams
{
    [Serializable]
    public class SkyParamsList : SortedParamsList<Borodar.FarlandSkies.CloudyCrownPro.DotParams.SkyParam>
    {
        public SkyParamsList() { }

        public SkyParam GetParamPerTime(float currentTime) { return default; }
    }
}
