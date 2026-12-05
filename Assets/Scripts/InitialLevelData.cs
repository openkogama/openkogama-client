using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

public class InitialLevelData
{
    public List<BadgeUrlData> BadgeUrlData;
    public int Level;
    public int XP;
    public XPLevelLimits XPLevelLimits;

    [Preserve]
    public InitialLevelData() { }

    public override string ToString()
    {
        return $"BadgeUrlData.Length {BadgeUrlData.Count}. Level {Level}. XP {XP}. XPLevelLimits {XPLevelLimits}.";
    }
}
