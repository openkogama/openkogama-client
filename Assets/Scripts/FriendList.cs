using System;
using System.Collections.Generic;
using System.Reflection;
using MV.Common;
using UnityEngine.Events;

public class FriendList
{
    public OnFriendListUpdatedDelegate OnFriendListUpdated;
    public OnFriendRequestUpdated OnFriendRequestAccepted;
    public UnityAction OnFriendRequestReceived;
    public UnityAction<int> OnPendingCountChanged;
    private Dictionary<int, Friend> friends;
    private Dictionary<int, Friend> pending;
    private List<int> pendingNotifications;

    public Dictionary<int, Friend> Friends { get => default; }
    public Dictionary<int, Friend> Pending { get => default; }
    public List<int> PendingProfileIds { get => default; }
    public Friend this[int friendID] { get => default; }

    public delegate void OnFriendListUpdatedDelegate();

    public delegate void OnFriendRequestUpdated(Friend friend);

    public FriendList() { }

    private void OnPlayersLoaded() { }
    public void AddFriend(int friendID, int profileID, int friendProfileID, FriendStatus status) { }
    public void UpdateFriend(int friendID, int profileID, FriendStatus status) { }
    public bool IsFriend(int profileID) { return default; }
    public Friend GetFriendByProfileID(int profileID) { return default; }
    public Dictionary<int, MVPlayer> GetOnlineFriends() { return default; }
    private void RemoveFromPendingByProfileID(int profileID) { }
}
