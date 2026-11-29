using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrentProgressNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text scoreText;
    [SerializeField]
    private UnityEngine.UI.Text warningText;
    [SerializeField]
    private UnityEngine.UI.Text currentProgressText;
    [SerializeField]
    private NotificationFade fader;
    [SerializeField]
    private List<WinninConditionImage> winningConditionImages;
    private int avatarStartTime;
    private bool shouldShowCurrentTime;
    private GameStatCounterType currentDisplayedStatType;

    protected override NotificationLifetime Lifetime { get => default; }

    [Serializable]
    private class WinninConditionImage
    {
        [SerializeField]
        public GameStatCounterType Key;
        [SerializeField]
        public Image Value;

        public WinninConditionImage() { }
    }

    public CurrentProgressNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void SelectWinningConditionImage(GameStatCounterType winningConditionType, MVPlayer player) { }
    private void SetWarningText(GameStatCounterType winningConditionType, int scoreLeft) { }
    private void DestroyNotification() { }
    protected override void Update() { }
    private int GetStartTime() { return default; }
    private int CalculateCurrentTime(int startTime) { return default; }
    private static int GetScoreLeftToWin(GameStatCounterType counterType, int scoreCount) { return default; }
    private int ConvertSecondsToMilliSeconds(float seconds) { return default; }
}
