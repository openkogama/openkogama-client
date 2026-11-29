using System;
using UnityEngine;

public class ScoreBoardController : MonoBehaviour
{
    [SerializeField]
    private ScoreBoardSingleBase scoreboardSingle;
    [SerializeField]
    private ScoreBoardTeamBase scoreboardTeam;

    public ScoreBoardController() { }

    public ScoreBoardBase GetInstantiatedScoreboard(WinningConditionType winConType) { return default; }
}
