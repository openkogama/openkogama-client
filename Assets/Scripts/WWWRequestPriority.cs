using System;

public enum WWWRequestPriority
{
    WaitUntilSyncronizingIsDone = 0,
    ExecuteWhileSyncronizing = 1,
    ExecuteIgnoreAllConstraints = 2
}
