using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum IncrementStatRequestType : short
    {
        InterstitialAdRequest = 0,
        RewardedAdRequest = 1,
        Died = 2,
        FPS = 3,
        JoinCompleted = 4,
        Error = 5,
        OnGoingError = 6,
        PlayerHasEnteredWorldFirstTime = 7
    }
}
