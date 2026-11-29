using System;
using UnityEngine;
using UnityEngine.EventSystems;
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
    public void OnAcceptFriendClicked() { }
    public void OnFriendRequestCanceled() { }
    public void OnAddFriendClicked() { }
    public void OnViewProfileClicked() { }
    public void OnOpenAdminController() { }
    private void FriendRequestReceived() { }
    private void PendingCountChanged(int count) { }
    private void OnDestroy() { }
    private void SetupFriendButtons() { }
    private void PostErrorPopup(string error) { }
    private bool ValidateFriendRequest(ref string error) { return default; }
}
