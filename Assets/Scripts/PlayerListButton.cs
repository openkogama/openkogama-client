using System;
using System.Collections.Generic;
using Gamestrap;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerListButton : MonoBehaviour
{
    [SerializeField]
    private PlayerListsLayout playerListsPrefab;
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private UnityEngine.UI.Text playersCount;
    [SerializeField]
    private Image notification;
    [SerializeField]
    private ColorStyleObject colorStyleObject;
    [SerializeField]
    private GradientEffect gradientEffect;
    [Header("Team Color Integration")]
    [SerializeField]
    private bool updateGradient;
    [SerializeField]
    private bool updateButtonColors;
    [Range(0f, 1f)]
    [SerializeField]
    private float gradientDarkenAmount;
    private GameObject currPlayerLists;
    private Dictionary<int, MVPlayer> prevPlayerListState = new Dictionary<int, MVPlayer>();
    private bool useColorStyle;

    public PlayerListButton() { }

    private void Awake()
    {
        MVPlayerContainer mVPlayerContainer = MVGameControllerBase.Game.MVPlayerContainer;
        mVPlayerContainer.OnPlayerListChanged = (Action)Delegate.Combine(mVPlayerContainer.OnPlayerListChanged, new Action(UpdateButton));
        MVTeamManager teamManager = MVGameControllerBase.Game.TeamManager;
        teamManager.OnTeamsUpdated = (MVTeamManager.OnTeamsUpdatedDelegate)Delegate.Combine(teamManager.OnTeamsUpdated, new MVTeamManager.OnTeamsUpdatedDelegate(UpdateButton));
        FriendList friends = MVGameControllerBase.Game.Friends;
        friends.OnFriendRequestReceived = (UnityAction)Delegate.Combine(friends.OnFriendRequestReceived, new UnityAction(ViewNotification));
        FriendList friends2 = MVGameControllerBase.Game.Friends;
        friends2.OnPendingCountChanged = (UnityAction<int>)Delegate.Combine(friends2.OnPendingCountChanged, new UnityAction<int>(PendingCountChanged));
        MVPlayerContainer mVPlayerContainer2 = MVGameControllerBase.Game.MVPlayerContainer;
        mVPlayerContainer2.OnPlayerListLoaded = (Action)Delegate.Combine(mVPlayerContainer2.OnPlayerListLoaded, new Action(OnPlayerListReady));
        UpdateButton();
    }

    private void OnDestroy() { }
    private void OnPlayerListReady() { }

    private void PendingCountChanged(int pending)
    {
        notification.gameObject.SetActive(pending > 0);
    }

    private void ViewNotification()
    {
        notification.gameObject.SetActive(value: true);
    }

    public void CreatePlayerList() { }
    private void UpdateButton() { }

    private void UpdatePlayersCount()
    {
        playersCount.text = MVGameControllerBase.Game.MVPlayerContainer.Count.ToString();
    }

    private void UpdateTeamColor()
    {
        if (MVGameControllerBase.Game.TeamManager.TeamCount() <= 1)
        {
            Styles.SetStyle(button, ButtonStyle.RegularButton, MVTeam.None);
            return;
        }
        MVTeam team = MVGameControllerBase.Game.LocalPlayer.Team;
        Styles.SetStyle(button, ButtonStyle.RegularButton, team);
    }
}
