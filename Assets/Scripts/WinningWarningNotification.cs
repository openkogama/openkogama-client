using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinningWarningNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text scoreText;
    [SerializeField]
    private UnityEngine.UI.Text warningText;
    [SerializeField]
    private UnityEngine.UI.Text userNameText;
    [SerializeField]
    private NotificationFade fader;
    [SerializeField]
    private List<WinninConditionImage> winningConditionImages;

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

    public WinningWarningNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void SelectWinningConditionImage(GameStatCounterType winningConditionType, MVPlayer player) { }
    private void SetWarningText(GameStatCounterType winningConditionType, int scoreLeft) { }
    private void DestroyNotification() { }
}
