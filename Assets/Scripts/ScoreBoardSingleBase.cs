using System;

public class ScoreBoardSingleBase : ScoreBoardBase
{
    public ScoreBoardSingleBase() { }

    public override void OnStatsChange(int actorNumber, int scoreCount) { }
    public override void Initialize(GameStatCounterType statType) { }
    public override void ReSortScoreBoard() { }
    protected void OnPlayerListChanged() { }
    protected override void HandleParticipantListChanged() { }
    private void AddPlayersToScoreBoard() { }
    private void OnEnable() { }
}
