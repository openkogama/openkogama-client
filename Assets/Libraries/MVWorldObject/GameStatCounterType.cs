using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public enum GameStatCounterType : byte
{
    None = 0,
    Kill = 1,
    Flag = 2,
    Collectible = 3,
    Time = 4,
    FlagCaptured = 5,
    OculusKill = 6,
    GameCoin = 7,
    TimeAttackFlag = 8
}
