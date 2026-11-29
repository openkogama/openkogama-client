using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.UI;

public class LocalPlayerScore : MonoBehaviour
{
    [SerializeField]
    private int scoreBoardCount;
    [SerializeField]
    private Image background;
    [SerializeField]
    private UnityEngine.UI.Text playerNameText;
    [SerializeField]
    private UnityEngine.UI.Text scoreText;
    [SerializeField]
    private UnityEngine.UI.Text rankingText;
    [SerializeField]
    private GameObject memberUI;
    [SerializeField]
    private UnityEngine.UI.Text memberRankingText;
    [SerializeField]
    private GameStatCounterType statTypeToShow;

    public LocalPlayerScore() { }

    public void Initialize() { }
    public void Activate() { }
    private int GetLocalPlayerRanking(GameStatCounterType statType, MVTeam localTeam, int localActorNumber, int localScore) { return default; }
    private void Show(GameStatCounterType statType, MVTeam localTeam, int currentRanking, int localScore) { }
}
