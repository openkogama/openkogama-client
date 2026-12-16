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
    private bool updateGradient = true;
    [SerializeField]
    private bool updateButtonColors = true;
    [Range(0f, 1f)]
    [SerializeField]
    private float gradientDarkenAmount = 0.86f;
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

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            MVPlayerContainer mVPlayerContainer = MVGameControllerBase.Game.MVPlayerContainer;
            mVPlayerContainer.OnPlayerListChanged = (Action)Delegate.Remove(mVPlayerContainer.OnPlayerListChanged, new Action(UpdateButton));
            MVTeamManager teamManager = MVGameControllerBase.Game.TeamManager;
            teamManager.OnTeamsUpdated = (MVTeamManager.OnTeamsUpdatedDelegate)Delegate.Remove(teamManager.OnTeamsUpdated, new MVTeamManager.OnTeamsUpdatedDelegate(UpdateButton));
            FriendList friends = MVGameControllerBase.Game.Friends;
            friends.OnFriendRequestReceived = (UnityAction)Delegate.Remove(friends.OnFriendRequestReceived, new UnityAction(ViewNotification));
            FriendList friends2 = MVGameControllerBase.Game.Friends;
            friends2.OnPendingCountChanged = (UnityAction<int>)Delegate.Remove(friends2.OnPendingCountChanged, new UnityAction<int>(PendingCountChanged));
            MVPlayerContainer mVPlayerContainer2 = MVGameControllerBase.Game.MVPlayerContainer;
            mVPlayerContainer2.OnPlayerListLoaded = (Action)Delegate.Remove(mVPlayerContainer2.OnPlayerListLoaded, new Action(OnPlayerListReady));
        }
    }

    private void OnPlayerListReady()
    {
        MVPlayerContainer mVPlayerContainer = MVGameControllerBase.Game.MVPlayerContainer;
        mVPlayerContainer.OnPlayerListLoaded = (Action)Delegate.Remove(mVPlayerContainer.OnPlayerListLoaded, new Action(OnPlayerListReady));
        foreach (MVPlayer value in MVGameControllerBase.Game.MVPlayerContainer.ActivePlayers)
        {
            if (MVGameControllerBase.Game.Friends.Pending.ContainsKey(value.ProfileID))
            {
                notification.gameObject.SetActive(value: true);
                break;
            }
        }
    }

    private void PendingCountChanged(int pending)
    {
        notification.gameObject.SetActive(pending > 0);
    }

    private void ViewNotification()
    {
        notification.gameObject.SetActive(value: true);
    }

    public void CreatePlayerList()
    {
        prevPlayerListState = new Dictionary<int, MVPlayer>();
        foreach (MVPlayer value in MVGameControllerBase.Game.MVPlayerContainer.ActivePlayers)
        {
            prevPlayerListState.Add(value.ActorNr, value);
        }
        notification.gameObject.SetActive(value: false);
        if (currPlayerLists != null)
        {
            currPlayerLists = null;
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
            {
                handler.PopGroups(UIGroupFlags.InventoryUI | UIGroupFlags.InventoryUISubMenu);
            });
            return;
        }
        PlayerListsLayout playerListsLayout = UnityEngine.Object.Instantiate(playerListsPrefab);
        currPlayerLists = playerListsLayout.gameObject;
        WinningConditionControl.TryGetPrioritizedStat(out var statType);
        playerListsLayout.Initialize(playerListsPrefab, statType, UIPushOption.HideAll);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(currPlayerLists.gameObject, UIPushOption.HideAll, null, UIGroupFlags.InventoryUI);
        });
    }

    private void UpdateButton()
    {
        UpdatePlayersCount();
        UpdateTeamColor();
        foreach (MVPlayer value in MVGameControllerBase.Game.MVPlayerContainer.ActivePlayers)
        {
            if (MVGameControllerBase.Game.Friends.PendingProfileIds.Contains(value.ProfileID) && !prevPlayerListState.ContainsKey(value.ProfileID))
            {
                notification.gameObject.SetActive(value: true);
                break;
            }
        }
        prevPlayerListState = new Dictionary<int, MVPlayer>();
        foreach (MVPlayer value2 in MVGameControllerBase.Game.MVPlayerContainer.ActivePlayers)
        {
            prevPlayerListState.Add(value2.ActorNr, value2);
        }
    }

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
