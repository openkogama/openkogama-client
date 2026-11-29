using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class PlayerListHold : PlayerListBase
{
    private int score;
    private int playerCount;
    private MVTeam team;
    private GameStatCounterType typeToDisplay;
    private List<PlayerElementHoldData> playerElementList;
    [SerializeField]
    private RectTransform contentPanel;
    [SerializeField]
    private PlayerElementHold playerElementPrefab;
    [SerializeField]
    private TeamTab teamTab;
    [SerializeField]
    private List<ScoreIconDef> winningConditionIcons;

    public override MVTeam Team { get => default; }
    public override int PlayerCount { get => default; }
    public override int Score { get => default; }

    private struct PlayerElementHoldData
    {
        public int score;
        public PlayerElementHold playerElement;
    }

    [Serializable]
    private class ScoreIconDef
    {
        public GameStatCounterType scoreType;
        public GameObject icon;

        public ScoreIconDef() { }
    }

    public PlayerListHold() { }

    public override void Initialize(MVTeam team, int score, GameStatCounterType typeToDisplay) { }
    public override void Add(MVPlayer player) { }
    private PlayerElementHoldData CreatePlayerElementHoldData(int score, PlayerElementHold playerElementHold) { return default; }
    private void SortAfterScore(PlayerElementHoldData playerElementHoldData) { }
}
