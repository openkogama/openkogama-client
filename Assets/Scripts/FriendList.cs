using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;

public class FriendList
{
    public OnFriendListUpdatedDelegate OnFriendListUpdated;
    public OnFriendRequestUpdated OnFriendRequestAccepted;
    public UnityAction OnFriendRequestReceived;
    public UnityAction<int> OnPendingCountChanged;
    private Dictionary<int, Friend> friends = new Dictionary<int, Friend>();
    private Dictionary<int, Friend> pending = new Dictionary<int, Friend>();
    private List<int> pendingNotifications = new List<int>();

    public Dictionary<int, Friend> Friends => friends;
    public Dictionary<int, Friend> Pending => pending;
    public List<int> PendingProfileIds => pendingNotifications;

    public Friend this[int friendID]
    {
        get
        {
            if (!friends.ContainsKey(friendID))
            {
                if (!pending.ContainsKey(friendID))
                {
                    return null;
                }
                return pending[friendID];
            }
            return friends[friendID];
        }
    }

    public delegate void OnFriendListUpdatedDelegate();

    public delegate void OnFriendRequestUpdated(Friend friend);

    public FriendList()
    {
        MVPlayerContainer mVPlayerContainer = MVGameControllerBase.Game.MVPlayerContainer;
        mVPlayerContainer.OnPlayerListLoaded = (Action)Delegate.Combine(mVPlayerContainer.OnPlayerListLoaded, new Action(OnPlayersLoaded));
    }

    private void OnPlayersLoaded() { }
    public void AddFriend(int friendID, int profileID, int friendProfileID, FriendStatus status) { }
    public void UpdateFriend(int friendID, int profileID, FriendStatus status) { }

    public bool IsFriend(int profileID)
    {
        Friend friendByProfileID = GetFriendByProfileID(profileID);
        return friendByProfileID != null && friendByProfileID.status == FriendStatus.Accepted;
    }

    public Friend GetFriendByProfileID(int profileID)
    {
        if (friends.Any((KeyValuePair<int, Friend> f) => f.Value.profileID == profileID))
        {
            return friends.First((KeyValuePair<int, Friend> f) => f.Value.profileID == profileID).Value;
        }
        if (pending.Any((KeyValuePair<int, Friend> f) => f.Value.profileID == profileID))
        {
            return pending.First((KeyValuePair<int, Friend> f) => f.Value.profileID == profileID).Value;
        }
        return null;
    }

    public Dictionary<int, MVPlayer> GetOnlineFriends() { return default; }

    private void RemoveFromPendingByProfileID(int profileID)
    {
        List<int> list = new List<int>();
        List<int> list2 = new List<int>();
        foreach (int key in pending.Keys)
        {
            Friend friend = pending[key];
            if (friend.profileID == profileID)
            {
                list.Add(key);
                list2.Add(profileID);
                break;
            }
        }
        for (int i = 0; i < list.Count; i++)
        {
            pending.Remove(list[i]);
        }
        for (int j = 0; j < list2.Count; j++)
        {
            pendingNotifications.Remove(list2[j]);
        }
        if (OnFriendListUpdated != null)
        {
            OnFriendListUpdated();
        }
    }
}
