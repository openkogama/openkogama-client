using System;
using MV.Common;

public class XPProgressData
{
    private XPLevelLimits xpLevelLimits;
    private int playerCurrentXP;
    private XPRewardType xpId;
    private int memberCount;
    private int xpDelta;

    public XPLevelLimits XPLevelLimits { set { } }
    public int NextXP { get => default; }
    public int PrevXP { get => default; }
    public XPRewardType XpID { get => default; set { } }
    public int XP { get => default; set { } }
    public int MemberCount { get => default; set { } }
    public string XPString { get => default; }
    public int XPDelta { get => default; set { } }
    public int XpRel { get => default; }
    public int XpNextRel { get => default; }
    public bool XPLimitExceeded { get => default; }
    public int Level { get => default; }

    public XPProgressData(int playerCurrentXP, XPLevelLimits xpLevelLimits) { }
}
