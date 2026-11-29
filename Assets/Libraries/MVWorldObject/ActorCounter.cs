using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class ActorCounter
{
    private int count;

    public int Count { get => default; }

    public ActorCounter(int value) { }
    public ActorCounter(BytePacker bp) { }

    public int Increment(int value) { return default; }
    public override string ToString() { return default; }
}
