using System;

namespace Assets.Scripts.AdIntegration
{
    public enum InterstitialAdResult
    {
        ErrorClient = 0,
        ErrorInternal = 1,
        ErrorTimeout = 2,
        Done = 3
    }
}
