using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class ScoreBoardBase : MonoBehaviour
{
    protected GameStatCounterType statType;
    [SerializeField]
    protected List<ScoreData> scoreBoardPlayerData;
    protected float backgroundAlpha;

    [Serializable]
    protected class ScoreData
    {
        public UnityEngine.UI.Text ScoreText;
        public UnityEngine.UI.Text NameText;
        public UnityEngine.UI.Text PlacementText;
        public int Id;
        public int Score;
        public Image Background;
        public GameObject MemberUI;
        public UnityEngine.UI.Text MemberPlacementText;
        public bool ShouldShowMemberUI;

        public ScoreData() { }
    }

    protected ScoreBoardBase() { }

    public abstract void OnStatsChange(int id, int scoreCount);
    public virtual void Initialize(GameStatCounterType statType) { }
    public void ChangeStatType(GameStatCounterType statType) { }
    public virtual void ReSortScoreBoard() { }
    protected void OnWinningConditionFulfilled(IWinningCondition winningCondition) { }
    protected void SortNewScore(string playerName, int id, int scoreCount, bool activateMemberUI = false) { }
    private bool HandleAlreadyOnScoreBoard(int id, int newScore) { return default; }
    protected bool IsNewScoreBetter(int newScore, int oldScore) { return default; }
    protected virtual bool IsNewScoreBetter(int newScore, int oldScore, int newId, int oldId) { return default; }
    protected virtual string ScoreIntoString(int score) { return default; }
    protected void OnDestroy() { }
    protected virtual void UnSubscribeToCallbacks() { }
    protected virtual Color GetBackgroundColor(int id) { return default; }
    protected abstract void HandleParticipantListChanged();
    private void SetPlacementTextForIndex(int index) { }
    protected void ResetScoreBoard() { }
    private void SetActiveMemberUI(int index, bool shouldBeActive) { }
}
