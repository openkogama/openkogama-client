using System;
using MV.WorldObject;

public struct SlopeBleedFaceTargets
{
    public int fromPrevoiusCornerTargetface;
    public int fromNextCornerTargetface;

    public SlopeBleedFaceTargets(Face pFaceTarget, Face nFaceTarget)
    {
        fromPrevoiusCornerTargetface = (int)pFaceTarget;
        fromNextCornerTargetface = (int)nFaceTarget;
    }
}
