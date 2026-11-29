using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerElement : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private UnityEngine.UI.Text playerName;
    [SerializeField]
    private UnityEngine.UI.Text rank;
    [SerializeField]
    private UnityEngine.UI.Text score;
    [SerializeField]
    private GameObject memberUI;
    [SerializeField]
    private UnityEngine.UI.Text memberRank;
    [SerializeField]
    private Image nonMemberUI;
    [SerializeField]
    private UnityEngine.UI.Button playerNameAndScoreButton;
    [SerializeField]
    private List<Image> backgrounds;
    [SerializeField]
    private PlayerSocialPopup playerSocialPopupPrefab;
    [SerializeField]
    private UnityEngine.UI.Button dotsImage;
    [SerializeField]
    private UnityEngine.UI.Button incomingFriendRequestRedDot;
    [SerializeField]
    private Image underline;
    private string realPlayerName;
    private bool subscriber;
    private int profileId;

    public string PlayerName { get => default; }

    public PlayerElement() { }

    public void Initialize(MVPlayer player, GameStatCounterType typeToDisplay, int scoreValue) { }
    public void OnPlayerClicked() { }
    public void OnPointerEnter(PointerEventData eventData) { }
    public void OnPointerExit(PointerEventData eventData) { }
    public void UpdateScoreIndex() { }
    private void ActivateSubscriberUI(bool isFriend) { }
}
