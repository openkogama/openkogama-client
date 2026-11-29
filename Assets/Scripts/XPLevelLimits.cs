using System;
using UnityEngine.Scripting;

public class XPLevelLimits
{
    public int PrevXP { get; set; }
    public int NextXP { get; set; }
    public int Level { get; set; }
    public int XPNextRel { get => default; }

    [Preserve]
    public XPLevelLimits() { }
    public XPLevelLimits(int prevXp, int nextXp, int level) { }

    public int XpRel(int currentXp) { return default; }
    public bool Validate(int currentXp) { return default; }
    public override string ToString() { return default; }
}
