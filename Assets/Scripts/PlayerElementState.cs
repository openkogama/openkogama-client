using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerElementState : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button requestFriendship;
    [SerializeField]
    private UnityEngine.UI.Button pendingFriendship;
    [SerializeField]
    private UnityEngine.UI.Button acceptFriendRequest;
    [SerializeField]
    private UnityEngine.UI.Button cancel;
    [SerializeField]
    private UnityEngine.UI.Button manageUserButton;
    [SerializeField]
    private AdminToolController adminToolsPrefab;
    [SerializeField]
    private OwnerToolController ownerToolsPrefab;
    [SerializeField]
    private UnityEngine.UI.Text playerName;

    public PlayerElementState() { }

    public void Initialize(MVPlayer player, Friend friend)
    {
        SetupButtons(player, friend);
        SetButtonVisibility(player, friend);
    }

    public void OpenUserManagement() { }
    private void SetButtonVisibility(MVPlayer player, Friend friend) { }

    private void SetupButtons(MVPlayer player, Friend friend)
    {
        requestFriendship.onClick.AddListener(() =>
        {
            try
            {
                ValidateFriendRequest();
                string errorText = string.Empty;
                if (!MVGameControllerBase.OperationRequests.RequestFriendShipByID(player.ProfileID, ref errorText))
                {
                    ExecuteEvents.ExecuteHierarchy(gameObject, null, (IModalPopupCreator x, BaseEventData y) =>
                    {
                        x.Create(errorText, "Error: ");
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.Log(ex.Message);
                Debug.LogWarning("Remember to hook up errors to console");
            }
        });
        acceptFriendRequest.onClick.AddListener(() =>
        {
            try
            {
                ValidateFriendRequest();
                MVGameControllerBase.OperationRequests.RequestAcceptFriendShip(friend.friendID);
            }
            catch (Exception ex)
            {
                Debug.Log(ex.Message);
                Debug.LogWarning("Remember to hook up errors to console");
            }
        });
        cancel.onClick.AddListener(() =>
        {
            MVGameControllerBase.OperationRequests.RequestRejectFriendShip(friend.friendID);
        });
        pendingFriendship.onClick.AddListener(() =>
        {
            MVGameControllerBase.OperationRequests.RequestRejectFriendShip(friend.friendID);
        });
    }

    private void ValidateFriendRequest()
    {
        int level = MVGameControllerBase.Game.LocalPlayer.Level;
        int friendsLimit = BadgeManager.GetFriendsLimit(level);
        int count = MVGameControllerBase.Game.Friends.Friends.Count;
        if (count < friendsLimit)
        {
            return;
        }
        int num = level + 1;
        int friendsLimit2 = BadgeManager.GetFriendsLimit(num);
        string format = TM._("You can only have {0} friends at level {1}. Get to level {2} and you can have {3} friends.");
        format = string.Format(format, friendsLimit, level, num, friendsLimit2);
        MVGameControllerBase.PostGameMsg(MVGameMsgType.AdminMsg, TM._("Your friendlist is full"));
        throw new Exception(format);
    }
}
