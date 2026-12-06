using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerSocialPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text playerName;
    [SerializeField]
    private GameObject subscriberFrame;
    [SerializeField]
    private GameObject viewProfileButton;
    [SerializeField]
    private GameObject addFriendButton;
    [SerializeField]
    private GameObject pendingFriendship;
    [SerializeField]
    private GameObject cancel;
    [SerializeField]
    private GameObject acceptFriendRequest;
    [SerializeField]
    private GameObject friendButtonsGameObject;
    [SerializeField]
    private GameObject isFriendTextObject;
    [SerializeField]
    private UnityEngine.UI.Button manageUserButton;
    [SerializeField]
    private AdminToolController adminToolsPrefab;
    [SerializeField]
    private OwnerToolController ownerToolsPrefab;
    private int profileId;
    private Friend friend;

    public PlayerSocialPopup() { }

    public void Initialize(int remotePlayerProfileId, string name, bool isSubscriber) { }

    public void OnAcceptFriendClicked()
    {
        string error = string.Empty;
        if (ValidateFriendRequest(ref error))
        {
            MVGameControllerBase.OperationRequests.RequestAcceptFriendShip(friend.friendID);
        }
        else
        {
            PostErrorPopup(error);
        }
    }

    public void OnFriendRequestCanceled()
    {
        Friend friendByProfileID = MVGameControllerBase.Game.Friends.GetFriendByProfileID(profileId);
        MVGameControllerBase.OperationRequests.RequestRejectFriendShip(friendByProfileID.friendID);
        SetupFriendButtons();
    }

    public void OnAddFriendClicked()
    {
        string error = string.Empty;
        if (!ValidateFriendRequest(ref error) || !MVGameControllerBase.OperationRequests.RequestFriendShipByID(profileId, ref error))
        {
            PostErrorPopup(error);
        }
        else
        {
            SetupFriendButtons();
        }
    }

    public void OnViewProfileClicked()
    {
        Debug.Log("Goto profile of player: " + profileId);
        BrowserCommGotoRequests.GotoPlayerProfile(profileId, newTab: true);
    }

    public void OnOpenAdminController() { }

    private void FriendRequestReceived()
    {
        SetupFriendButtons();
    }

    private void PendingCountChanged(int count)
    {
        SetupFriendButtons();
    }

    private void OnDestroy()
    {
        FriendList friends = MVGameControllerBase.Game.Friends;
        friends.OnFriendRequestReceived = (UnityAction)Delegate.Remove(friends.OnFriendRequestReceived, new UnityAction(FriendRequestReceived));
        FriendList friends2 = MVGameControllerBase.Game.Friends;
        friends2.OnPendingCountChanged = (UnityAction<int>)Delegate.Remove(friends2.OnPendingCountChanged, new UnityAction<int>(PendingCountChanged));
        FriendList friends3 = MVGameControllerBase.Game.Friends;
        friends3.OnFriendListUpdated = (FriendList.OnFriendListUpdatedDelegate)Delegate.Remove(friends3.OnFriendListUpdated, new FriendList.OnFriendListUpdatedDelegate(SetupFriendButtons));
    }

    private void SetupFriendButtons()
    {
        pendingFriendship.gameObject.SetActive(value: false);
        cancel.gameObject.SetActive(value: false);
        acceptFriendRequest.gameObject.SetActive(value: false);
        friend = MVGameControllerBase.Game.Friends.GetFriendByProfileID(profileId);
        bool flag = friend != null;
        addFriendButton.SetActive(!flag);
        if (flag)
        {
            if (friend.status == FriendStatus.Pending)
            {
                bool flag2 = MVGameControllerBase.Game.Friends.Friends.ContainsValue(friend);
                pendingFriendship.gameObject.SetActive(flag2);
                cancel.gameObject.SetActive(!flag2);
                acceptFriendRequest.gameObject.SetActive(!flag2);
            }
            bool flag3 = friend.status == FriendStatus.Accepted;
            if (flag3)
            {
                playerName.color = Styles.GetColor(ColorStyle.FriendGreen);
            }
            friendButtonsGameObject.SetActive(!flag3);
            isFriendTextObject.SetActive(flag3);
        }
    }

    private void PostErrorPopup(string error)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IModalPopupCreator x, BaseEventData y) =>
        {
            x.Create(error, "Error: ");
        });
    }

    private bool ValidateFriendRequest(ref string error)
    {
        int level = MVGameControllerBase.Game.LocalPlayer.Level;
        int friendsLimit = BadgeManager.GetFriendsLimit(level);
        int count = MVGameControllerBase.Game.Friends.Friends.Count;
        if (count < friendsLimit)
        {
            return true;
        }
        int num = level + 1;
        int friendsLimit2 = BadgeManager.GetFriendsLimit(num);
        string format = TM._("You can only have {0} friends at level {1}. Get to level {2} and you can have {3} friends.");
        error = string.Format(format, friendsLimit, level, num, friendsLimit2);
        return false;
    }
}
