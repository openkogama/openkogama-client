using System;
using MV.Common;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class AwayMonitor
{
    private static AwayMonitor instance;
    private System.DateTime latestResetAFKTime;
    private readonly TimeSpan awayCheckFrequency = new TimeSpan(0, 0, 0, 59);
    private IdleKickTimes idleKickTimes;
    private State state;
    private bool idleKickEnabled = true;
    private System.DateTime latestMouseMoveTime;
    private const string mouseX = "Mouse X";
    private const string mouseY = "Mouse Y";
    private const string scroll = "Mouse ScrollWheel";
    private const string platformerLeft = "MoveLeft";
    private const string platformerRight = "MoveRight";
    private static bool allAxisAvailable;
    private static bool allPlatformerButtonsAvailable;

    public static bool IdleKickEnabled
    {
        get
        {
            return instance.idleKickEnabled;
        }
        set
        {
            instance.idleKickEnabled = value;
        }
    }

    public System.DateTime LatestMouseMoveTime => latestMouseMoveTime;

    private enum State
    {
        Active = 0,
        IdleAndWarned = 1,
        PendingKick = 2,
        Kicked = 3
    }

    private class IdleKickTimes
    {
        public int warningTimeMinutes;
        public int idleKickTimeMinutes;
        public readonly TimeSpan warningTimeSpan;
        public readonly TimeSpan idleKickTimeSpan;

        public IdleKickTimes(int warnAfterMinutes, int kickAfterMinutes)
        {
            warningTimeMinutes = warnAfterMinutes;
            idleKickTimeMinutes = kickAfterMinutes;
            warningTimeSpan = new TimeSpan(0, 0, warningTimeMinutes, 0);
            idleKickTimeSpan = new TimeSpan(0, 0, idleKickTimeMinutes, 0);
        }
    }

    private AwayMonitor()
    {
    }

    public static void Initialize(MVGameMode mode)
    {
        instance = new AwayMonitor();
        switch (mode)
        {
        case MVGameMode.Play:
            instance.idleKickTimes = new IdleKickTimes(5, 15);
            break;
        case MVGameMode.Edit:
        case MVGameMode.CharacterEditor:
            instance.idleKickTimes = new IdleKickTimes(15, 30);
            break;
        default:
            Debug.LogError(string.Concat("GameMode: ", mode, ", is not accounted"));
            break;
        }
    }

    public static void Destroy()
    {
        instance = null;
    }

    public static void UpdateMobile()
    {
        InternalUpdate();
        if (instance != null)
        {
            instance.CheckAndResolvePendingKick();
        }
    }

    public static void BackgroundUpdate()
    {
        instance.HandleIdle(fromBackgroundUpdate: true);
    }

    public static void InternalUpdate()
    {
        if (allAxisAvailable)
        {
            instance.UpdateMouse();
        }
        else if (allPlatformerButtonsAvailable)
        {
            instance.UpdateButtons();
        }
        else if (CrossPlatformInputManager.AxisExists(mouseX) && CrossPlatformInputManager.AxisExists(mouseY))
        {
            allAxisAvailable = true;
        }
        else if (CrossPlatformInputManager.ButtonExists(platformerLeft) && CrossPlatformInputManager.ButtonExists(platformerRight))
        {
            allPlatformerButtonsAvailable = true;
        }
    }

    private void UpdateButtons()
    {
        if (CrossPlatformInputManager.GetButton(platformerLeft) || CrossPlatformInputManager.GetButton(platformerRight))
        {
            latestMouseMoveTime = DateTime.Now;
        }
    }

    public static void Update()
    {
        instance.UpdateMouse();
        instance.UpdateIdle();
        instance.CheckAndResolvePendingKick();
    }

    public static void UpdateIdleAction()
    {
        instance.latestMouseMoveTime = DateTime.Now;
    }

    private void UpdateIdle()
    {
        if (DateTime.Now - LatestMouseMoveTime < awayCheckFrequency && DateTime.Now - latestResetAFKTime > awayCheckFrequency)
        {
            BrowserComm.ToJavaScript.ExternalCall("resetAFKtimer");
            latestResetAFKTime = DateTime.Now;
        }
        if (idleKickEnabled)
        {
            HandleIdle(fromBackgroundUpdate: false);
        }
    }

    private void UpdateMouse()
    {
        if (MVInputWrapper.GetAxisRawWithoutSensitivity("Mouse ScrollWheel") > Mathf.Epsilon || MVInputWrapper.GetAxisRawWithoutSensitivity("Mouse X") > Mathf.Epsilon || MVInputWrapper.GetAxisRawWithoutSensitivity("Mouse Y") > Mathf.Epsilon)
        {
            latestMouseMoveTime = DateTime.Now;
        }
    }

    private void HandleIdle(bool fromBackgroundUpdate)
    {
        if (state == State.Kicked)
        {
            return;
        }
        TimeSpan timeSpan = DateTime.Now - LatestMouseMoveTime;
        if (timeSpan < idleKickTimes.warningTimeSpan)
        {
            state = State.Active;
        }
        else if (timeSpan > idleKickTimes.warningTimeSpan && state != State.IdleAndWarned)
        {
            if (!fromBackgroundUpdate)
            {
                MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, $"Idle. You will be kicked in {idleKickTimes.idleKickTimeMinutes - idleKickTimes.warningTimeMinutes} min.");
            }
            state = State.IdleAndWarned;
        }
        else if (timeSpan > idleKickTimes.idleKickTimeSpan && state != State.Kicked)
        {
            state = State.PendingKick;
        }
    }

    private void CheckAndResolvePendingKick()
    {
        if (instance.state == State.PendingKick)
        {
            MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, $"Kicked. Idle for {instance.idleKickTimes.idleKickTimeMinutes} min.");
            MVGameControllerBase.ApplicationQuit(new QuitIdle());
            instance.state = State.Kicked;
        }
    }
}
