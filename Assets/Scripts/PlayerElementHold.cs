using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerElementHold : MonoBehaviour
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
    private List<Image> backgrounds;
    [SerializeField]
    private Image redDot;

    public PlayerElementHold() { }

    public void Initialize(MVPlayer player, GameStatCounterType typeToDisplay, int scoreValue) { }
    public void UpdateScoreIndex() { }
    private void ActivateSubscriberUI(bool isFriend) { }
}
