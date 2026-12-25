using System;
using UnityEngine;

public class LockCursorManager3DMode : MonoBehaviour, ILockCursorManager
{
    public Action<bool> OnCursorLockChanged { get; set; }
    public bool RequestCursorLockAfterLoss { get; set; }

    public bool CursorLock
    {
        get
        {
            return TouchControls.CursorLocked;
        }
        set
        {
            CursorLog("Cursor locked: " + value);
            if (value)
            {
                LockCursor();
            }
            else
            {
                UnlockCursor();
            }
        }
    }

    public bool CursorLockWithoutCallback
    {
        set
        {
            if (value)
            {
                LockCursorWithoutCallback();
            }
            else
            {
                UnlockCursorWithoutCallback();
            }
        }
    }

    public LockCursorManager3DMode() { }

    protected static void CursorLog(string s) { }

    protected void OnApplicationFocus(bool focus)
    {
        if (!focus && !TouchControls.Available)
        {
            UnlockCursor();
        }
    }

    protected void LockCursor()
    {
        CursorLog("Really trying to lock cursor");
        if (!CursorLock)
        {
            TouchControls.CursorLocked = true;
            MVGameControllerBase.PlayModeUI.IsInPauseMenu = false;
        }
    }

    protected void LockCursorWithoutCallback()
    {
        CursorLog("Really trying to lock cursor2");
        if (!CursorLock)
        {
            TouchControls.CursorLocked = true;
        }
    }

    protected void UnlockCursor()
    {
        CursorLog("Really trying to unlock cursor");
        if (CursorLock)
        {
            TouchControls.CursorLocked = false;
            MVGameControllerBase.PlayModeUI.IsInPauseMenu = true;
        }
    }

    protected void UnlockCursorWithoutCallback()
    {
        CursorLog("Really trying to unlock cursor2");
        if (CursorLock)
        {
            TouchControls.CursorLocked = false;
        }
    }
}
