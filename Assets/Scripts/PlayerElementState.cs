using System;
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

    public void Initialize(MVPlayer player, Friend friend) { }
    public void OpenUserManagement() { }
    private void SetButtonVisibility(MVPlayer player, Friend friend) { }
    private void SetupButtons(MVPlayer player, Friend friend) { }
    private void ValidateFriendRequest() { }
}
