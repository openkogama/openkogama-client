using System;
using UnityEngine.Scripting;

namespace Assets.Scripts.AdIntegration
{
    public class ConsentData
    {
        public bool isAmerican = true;
        public bool isEuropean = true;
        public bool isChild;
        public bool hasConsented;

        [Preserve]
        public ConsentData() { }

        public override string ToString()
        {
            return $"isAmerican {isAmerican}. isEuropean {isEuropean}. isChild {isChild}. hasConSented {hasConsented}.";
        }
    }
}
