using System;
using UnityEngine.Scripting;

namespace Assets.Scripts.AdIntegration
{
    public class ConsentData
    {
        public bool isAmerican;
        public bool isEuropean;
        public bool isChild;
        public bool hasConsented;

        [Preserve]
        public ConsentData() { }

        public override string ToString() { return default; }
    }
}
