using System;
using System.Collections.Generic;
using Gamestrap;
using UnityEngine;
using UnityEngine.EventSystems;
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
    private Dictionary<int, MVPlayer> prevPlayerListState;
    private bool useColorStyle;

    public PlayerListButton() { }

    private void Awake() { }
    private void OnDestroy() { }
    private void OnPlayerListReady() { }
    private void PendingCountChanged(int pending) { }
    private void ViewNotification() { }
    public void CreatePlayerList() { }
    private void UpdateButton() { }
    private void UpdatePlayersCount() { }
    private void UpdateTeamColor() { }
}
