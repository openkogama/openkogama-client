using System;
using MV.WorldObject;

public struct SlopeBleedFaceTargets
{
    public int fromPrevoiusCornerTargetface;
    public int fromNextCornerTargetface;

    public SlopeBleedFaceTargets(Face pFaceTarget, Face nFaceTarget) : this() { }
}
