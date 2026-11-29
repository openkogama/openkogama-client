using System;

public class WaitForTicks
{
    public readonly int startTicks;
    private readonly uint maxTicks;

    public bool TimeIsUp { get => default; }

    public WaitForTicks(int milliseconds) { }

    public static int GetEnvironmentTick(int deltaMilliseconds) { return default; }
    public static int Diff(int startTicks) { return default; }
}
