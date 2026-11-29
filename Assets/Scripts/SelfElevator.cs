using System;
using System.Collections;
using System.Collections.Generic;

public class SelfElevator
{
    private static BitArray bits;
    private static ApplicationIntegrityLevel integrityLevel;
    private Dictionary<int, ApplicationIntegrityLevel> RID_to_ApplicationIntegrityLevel;

    public static bool InAdminGroupSet { get => default; }
    public static bool InAdminGroup { get => default; set { } }
    public static bool IsRunningAsAdminSet { get => default; }
    public static bool IsRunningAsAdmin { get => default; set { } }
    public static bool IsElevatedSet { get => default; }
    public static bool IsElevated { get => default; set { } }
    public static ApplicationIntegrityLevel IntegrityLevel { get => default; set { } }

    public enum ApplicationIntegrityLevel
    {
        Untrusted = 0,
        Low = 1,
        Medium = 2,
        High = 3,
        System = 4,
        Unknown = 5
    }

    private enum Bools
    {
        inAdminGroupSet = 0,
        inAdminGroup = 1,
        isRunningAsAdminSet = 2,
        isRunningAsAdmin = 3,
        isElevatedSet = 4,
        isElevated = 5,
        Size = 6
    }

    public SelfElevator() { }
    static SelfElevator() { }

    internal bool IsUserInAdminGroup() { return default; }
    internal bool IsRunAsAdmin() { return default; }
    internal bool IsProcessElevated() { return default; }
    internal int GetProcessIntegrityLevel() { return default; }
    private string GetExecutableName() { return default; }
    public void Elevate() { }
}
