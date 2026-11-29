using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class FriendRequestNotification : Notification
{
    private const int latestFriendId = -1;
    [SerializeField]
    private UnityEngine.UI.Text label;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;
    private int friendId;

    protected override NotificationLifetime Lifetime { get => default; }

    public FriendRequestNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void AcceptFriendship() { }
    public override void OnReturn() { }
    private bool ValidateFriendRequest() { return default; }
    protected override void Update() { }
}
