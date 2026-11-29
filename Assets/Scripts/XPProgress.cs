using System;
using MV.Common;
using UnityEngine.Networking;

public class XPProgress
{
    public OnXPProgressDataDelegate OnXPProgressData;
    private XPProgressData xpProgressData;

    public XPProgressData XPProgressData { get => default; }
    public int XP { get => default; }

    public delegate void OnXPProgressDataDelegate(XPProgressData xpProgress);

    public XPProgress(MVLocalPlayer player, InitialLevelData initialLevelData) { }

    public void Update(int currentPlayerXP, XPRewardType xpId, int XPdelta, int memberCount) { }
    private void UpdateLevel(int level) { }
    public void Destroy() { }
    private void XPLimitsCallback(UnityWebRequest result) { }
    private void OnXPLevelLimitsUpdated(XPLevelLimits xpLevelLimits) { }
}
