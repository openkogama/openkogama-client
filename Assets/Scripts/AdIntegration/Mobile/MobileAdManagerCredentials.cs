using System;

namespace Assets.Scripts.AdIntegration.Mobile
{
    public static class MobileAdManagerCredentials
    {
        public static void Setup(string identifier) { }
        public static AdMobCredentials GetAdMobCredentials() { return default; }
        private static AdMobCredentials GetDefault() { return default; }
    }
}
