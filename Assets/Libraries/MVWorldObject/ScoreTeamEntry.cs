using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class ScoreTeamEntry
{
    public readonly MVTeam team;
    public readonly int counter;

    public ScoreTeamEntry(MVTeam team, int counter)
    {
        this.team = team;
        this.counter = counter;
    }

    public override string ToString()
    {
        return $"Team: {team}. Counter: {counter}.";
    }
}
