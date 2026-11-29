using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class HighScores
{
    private bool byAscending;
    public readonly Dictionary<MVTeam, HighScore> highScores;
    public readonly GameStatCounterType gameStatCounterType;
    public readonly bool presentAsTeamScore;
    public readonly WinningConditionPresentStyle winningConditionPresentStyle;

    public HighScores(GameStatCounterType gameStatCounterType, Dictionary<MVTeam, TeamCounter> teamCounters, bool presentAsTeamScore, WinningConditionPresentStyle winningConditionPresentStyle, bool byAscending) { }

    public List<ScoreTeamEntry> GenerateTeamScores() { return default; }
    public List<ScoreActorEntry> GenerateActorScores() { return default; }
    public override string ToString() { return default; }
}
