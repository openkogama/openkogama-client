using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerListsHold : MonoBehaviour
{
    private PlayerListsHold playerListsPrefab;
    [SerializeField]
    private PlayerListHold playerListPrefab;
    [SerializeField]
    private GridLayoutGroup gridGroup;
    [SerializeField]
    private Vector2 cellSize1Team;
    [SerializeField]
    private Vector2 cellSize2Teams;
    [SerializeField]
    private Vector2 cellSize4Teams;
    private GameStatCounterType typeToDisplay;

    private class ScoreSorter : IComparer<MVPlayer>
    {
        public ScoreSorter() { }

        public int Compare(MVPlayer data1, MVPlayer data2) { return default; }
        private int PlayerValue(MVPlayer data) { return default; }
    }

    public PlayerListsHold() { }

    public void Initialize(PlayerListsHold playerListsPrefab, GameStatCounterType typeToDisplay) { }
    private void Start() { }
    private void OnDestroy() { }
    private void ReCreate() { }
    private void CreatePlayerLists(IEnumerable<MVPlayer> players, List<MVTeam> teams) { }
    private PlayerListHold CreatePlayerList(MVTeam team, int score) { return default; }
    private void SortPlayerListsAfterScore(Dictionary<MVTeam, PlayerListHold> playerLists, List<MVTeam> teams, GameStatCounterType typeToDisplay) { }
    private Dictionary<MVTeam, List<MVPlayer>> GetSortedTeamLists(IEnumerable<MVPlayer> players, List<MVTeam> teams) { return default; }
}
