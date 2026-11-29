using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class HighScore
{
    public List<ScoreActorEntry> highScoreEntries;
    public readonly int teamScore;

    public HighScore(int teamScore, Dictionary<int, ActorCounter> actorCounters) { }

    public void SortDescending() { }
    public override string ToString() { return default; }
}
