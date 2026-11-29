using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class GameStatCounterManager
{
    private List<GameStatCounterType> roundEndingStats;
    private List<GameStatCounterType> sessionPersistentStats;
    private List<GameStatCounterType> statsToRemoveOnActorLeave;
    private Dictionary<GameStatCounterType, TeamsCounter> persistentStats;
    private HashSet<MVTeam> activeTeams;
    protected Dictionary<GameStatCounterType, TeamsCounter> statTypeCounters;

    public HashSet<MVTeam> ActiveTeams { get => default; }

    public event EventHandler<OnCounterTypeChangedArgs> OnCounterTypeChanged;

    public GameStatCounterManager() { }

    public static bool IsNewScoreBetter(int newScore, int oldScore, GameStatCounterType statType) { return default; }
    public void OnTeamAdded(object sender, TeamEventArgs e) { }
    public void OnTeamRemoved(object sender, TeamEventArgs e) { }
    public int GetTeamCount(GameStatCounterType statType, MVTeam team) { return default; }
    public HighScores GetHighScores(GameStatCounterType statType, bool presentAsTeamScore, WinningConditionPresentStyle winningConditionPresentStyle, bool byAscending) { return default; }
    public int GetActorCount(GameStatCounterType counterType, MVTeam team, int actorNumber) { return default; }
    public void Increment(GameStatCounterType counterType, MVTeam team, int actorNumber, int value, int otherID, bool includeTeamScore) { }
    public void Update(GameStatCounterType counterType, int actorNumber, MVTeam team, int value, int otherID, bool includeTeamScore) { }
    public void RemoveStatsFromActor(int actorNumber) { }
    public void Clear() { }
    public void ClearStats() { }
    private void SendChangeEvent(int count, GameStatCounterType counterType, int actorNumber, MVTeam team, int otherID) { }
    private void Validate(int actorNumber, MVTeam team) { }
    private void AddIfNotPresent(GameStatCounterType statType) { }
    public override string ToString() { return default; }
    public void SetStats(byte[] data) { }
    public void SetStat(byte[] data) { }
    private void SetStat(BytePacker bp) { }
    private void AddPersistentStats() { }
    private void RemoveActorHighScoreFromTeam(int newBestScore, MVTeam team, GameStatCounterType statType) { }
    public void RemoveTeamScoreOnActorLeave(int actorNr, MVTeam team) { }
}
