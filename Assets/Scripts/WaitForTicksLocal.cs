using System;

public class WaitForTicksLocal
{
    public readonly int startTicks;
    private readonly uint maxTicks;

    public bool TimeIsUp { get => default; }

    public WaitForTicksLocal(int milliseconds) { }

    public static int GetEnvironmentTick(int deltaMilliseconds) { return default; }
    public static int Diff(int startTicks) { return default; }
}
