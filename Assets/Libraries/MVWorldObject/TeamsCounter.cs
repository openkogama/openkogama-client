using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class TeamsCounter
{
    protected Dictionary<MVTeam, TeamCounter> teamCounters;

    public TeamsCounter() { }
    public TeamsCounter(TeamsCounter teamCounterCopy) { }
    public TeamsCounter(BytePacker bp) { }

    public HighScores GetHighScores(GameStatCounterType gameStatCounterType, bool presentAsTeamScore, WinningConditionPresentStyle winningConditionPresentStyle, bool byAscending) { return default; }
    public int GetTeamCount(MVTeam team) { return default; }
    public int GetActorCount(MVTeam team, int actorNumber) { return default; }
    public int Increment(MVTeam team, int actorNumber, int value, bool includeTeamScore) { return default; }
    public int Update(MVTeam team, int actorNumber, int value, bool includeTeamScore) { return default; }
    public int UpdateTeam(MVTeam team, int value) { return default; }
    public void RemoveStatsFromActor(int actorNumber) { }
    public void RemoveTeam(MVTeam team) { }
    private void AddIfNotPresent(MVTeam team) { }
    public override string ToString() { return default; }
    public void GetActorWithBestScore(out int score, MVTeam team, GameStatCounterType statType, int excludedActorNr = -1) { score = default; }
}
