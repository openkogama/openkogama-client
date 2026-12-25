using System;
using System.Diagnostics;
using CodeStage.AntiCheat.Detectors;
using MV.Common;

public static class CheatHandling
{
    public static void Init()
    {
        if (ScriptHooks.Flag("antiban"))
        {
            return;
        }
        SpeedHackDetector.StartDetection(SpeedHackDetected, 1f, 3);
        ObscuredCheatingDetector.StartDetection(ObscuredCheatingDetected);
    }

    [Conditional("UNITY_STANDALONE_WIN")]
    public static void MachineBanDetected()
    {
        if (ScriptHooks.Flag("anticheat_off"))
        {
            return;
        }
        MVGameControllerBase.ApplicationQuit(null);
    }

    public static void CheatSoftwareRunningDetected()
    {
        if (ScriptHooks.Flag("anticheat_off"))
        {
            return;
        }
        ExecuteBan(CheatType.CheatSoftwareRunning);
    }

    public static void TextureHackDetected()
    {
        if (ScriptHooks.Flag("anticheat_off"))
        {
            return;
        }
        ExecuteBan(CheatType.TextureTampering);
    }

    private static void SpeedHackDetected()
    {
        ExecuteBan(CheatType.SpeedHack);
    }

    private static void ObscuredCheatingDetected()
    {
        ExecuteBan(CheatType.MemTampering);
    }

    private static void ExecuteBan(CheatType cheatType)
    {
        if (ScriptHooks.Flag("anticheat_off"))
        {
            return;
        }
        MVGameControllerBase.OperationRequests.Ban(cheatType);
        BrowserCommGotoRequests.GotoSignout();
    }
}
