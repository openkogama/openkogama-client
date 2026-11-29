using System;

namespace Borodar.FarlandSkies.CloudyCrownPro.DotParams
{
    [Serializable]
    public class StarsParamsList : SortedParamsList<Borodar.FarlandSkies.CloudyCrownPro.DotParams.StarsParam>
    {
        public StarsParamsList() { }

        public StarsParam GetParamPerTime(float currentTime) { return default; }
    }
}
