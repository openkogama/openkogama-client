using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WinningConditionDebriefing : MonoBehaviour, IDebriefing
{
    private const float FadeTime = 0.3f;
    [SerializeField]
    private CanvasGroup group;
    [SerializeField]
    private DebriefingWinnerGUI playerWinPrefab;
    [SerializeField]
    private DebriefingWinnerGUI teamWinPrefab;
    [SerializeField]
    private DebriefingWinnerGUI noWinnerPrefab;
    [SerializeField]
    private AvatarCapture captureCameraPrefab;
    private DebriefingWinnerGUI debriefing;
    private AvatarCapture captureCamera;

    public WinningConditionDebriefing() { }

    private void Start() { }
    private void OnWinningConditionReceived(IWinningCondition winningCondition) { }
    private void GenerateDebriefing(IWinningCondition winningCondition) { }
    public void SetupDebriefing(WinningConditionType winType, HighScores highScores, bool teamMode) { }
    private void SetupDebriefingPlayer(WinningConditionType winType, List<ScoreActorEntry> scoreActorEntries, GameStatCounterType counterType) { }
    private void SetupDebriefingTeam(WinningConditionType winType, List<ScoreTeamEntry> scoreTeamEntries, GameStatCounterType counterType) { }
    private void OnDisable() { }
    private void SetupDebriefingNoWinner() { }
    private IEnumerator ShowDebriefingCoroutine() { return default; }
    private void Clear() { }
    private void Update() { }
    private IEnumerator WaitForFadeOut() { return default; }
    private static string FormatCount(GameStatCounterType statType, int count) { return default; }
    private void RenderPlayerToRenderTexture(List<int> actorNrs) { }
    private List<ScoreTeamEntry> GetWinningTeamsFromScoreTeamEntries(List<ScoreTeamEntry> scoreTeamEntries, GameStatCounterType counterType) { return default; }
    private List<ScoreActorEntry> GetWinningActorsFromScoreActorEntries(List<ScoreActorEntry> scoreActorEntries, GameStatCounterType counterType) { return default; }
    private void ResetScoreWhenDone() { }
}
