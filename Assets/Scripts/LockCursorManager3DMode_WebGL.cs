using UnityEngine;

public class LockCursorManager3DMode_WebGL : LockCursorManager3DMode
{
    private static bool PointerIsLockedByCanvas => Cursor.lockState == CursorLockMode.Locked;
    private static bool PointerWasLockedByCanvas { get; set; }
    private static bool FocusLoss => PointerWasLockedByCanvas && !PointerIsLockedByCanvas;

    public LockCursorManager3DMode_WebGL() { }

    private void Awake()
    {
        PointerWasLockedByCanvas = PointerIsLockedByCanvas;
    }

    private void Update()
    {
        if (FocusLoss)
        {
            HandleFocusLoss();
        }
        PointerWasLockedByCanvas = PointerIsLockedByCanvas;
    }

    private void HandleFocusLoss()
    {
        Cursor.visible = true;
        if (!MVGameControllerBase.PlayModeUI.IsInPauseMenu)
        {
            MVGameControllerBase.PlayModeUI.IsInPauseMenu = true;
        }
    }
}
