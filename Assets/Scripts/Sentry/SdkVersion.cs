using System;

namespace Sentry
{
    [Serializable]
    public class SdkVersion
    {
        public string name;
        public string version;

        public SdkVersion() { }
    }
}
