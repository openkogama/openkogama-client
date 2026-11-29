using System;

public interface ILockCursorManager
{
    bool CursorLock { get; set; }
    bool RequestCursorLockAfterLoss { get; set; }
    bool CursorLockWithoutCallback { set; }
}
