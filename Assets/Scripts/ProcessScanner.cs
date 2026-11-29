using System;
using MV.WorldObject.AntiCheat;

public static class ProcessScanner
{
    private static extern void AddToBanList(string certificateSerialNumber, bool strictComparison);
    private static extern int ScanForForbiddenProcesses();
    private static extern void Cleanup();
    public static extern string GetLastExactFind();
    public static void Initialize(ApplicationDesc[] banList) { }
    public static void Destroy() { }
    public static void StartScan(ApplicationDesc[] banList) { }
}
