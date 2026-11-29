using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class TeamCounter
{
    private Dictionary<int, ActorCounter> actorCounters;
    private int teamCount;

    public int TeamCount { get => default; }
    public Dictionary<int, ActorCounter> ActorCounters { get => default; }
    public HighScore HighScore { get => default; }

    public TeamCounter() { }
    public TeamCounter(BytePacker bp) { }

    public int GetActorCount(int actorNumber) { return default; }
    public int Increment(int actorNumber, int value, bool includeTeamScore) { return default; }
    public int Update(int actorNumber, int value, bool includeTeamScore) { return default; }
    public int UpdateTeam(int value) { return default; }
    public void RemoveStatsFromActor(int actorNumber) { }
    public override string ToString() { return default; }
}
