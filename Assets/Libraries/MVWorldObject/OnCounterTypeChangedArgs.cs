using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class OnCounterTypeChangedArgs : EventArgs
{
    public readonly int count;
    public readonly GameStatCounterType counterType;
    public readonly int actorNumber;
    public readonly MVTeam team;
    public readonly int otherID;

    public OnCounterTypeChangedArgs(int count, GameStatCounterType counterType, int actorNumber, MVTeam team, int otherID) { }

    public override string ToString() { return default; }
}
