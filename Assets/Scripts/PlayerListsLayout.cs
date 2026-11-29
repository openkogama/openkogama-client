using System;
using System.Collections;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerListsLayout : MonoBehaviour
{
    private PlayerListsLayout playerListsPrefab;
    [SerializeField]
    private PlayerListBase playerListPrefab;
    [SerializeField]
    private GameObject topGrid;
    [SerializeField]
    private GameObject bottomGrid;
    private GameStatCounterType typeToDisplay;
    private UIPushOption pushOptions;

    private class ScoreSorter : IComparer<MVPlayer>
    {
        public ScoreSorter() { }

        public int Compare(MVPlayer data1, MVPlayer data2) { return default; }
        private int PlayerValue(MVPlayer data) { return default; }
    }

    public PlayerListsLayout() { }

    public void Initialize(PlayerListsLayout playerListsPrefab, GameStatCounterType typeToDisplay, UIPushOption pushOptions) { }
    private void Start() { }
    private void OnDestroy() { }
    private void ReCreate() { }
    private IEnumerator CreatePlayerLists(IEnumerable<MVPlayer> players, List<MVTeam> teams) { return default; }
    private PlayerListBase CreatePlayerList(MVTeam team, int score) { return default; }
    private Dictionary<MVTeam, List<MVPlayer>> GetSortedTeamLists(IEnumerable<MVPlayer> players, List<MVTeam> teams) { return default; }
    private void SortPlayerListsAfterScore(Dictionary<MVTeam, PlayerListBase> playerLists, List<MVTeam> teams, GameStatCounterType typeToDisplay) { }
}
