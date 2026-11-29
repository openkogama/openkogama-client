using System;
using UnityEngine;
using UnityEngine.UI;

public class XPBoostTracker : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text XPBoostText;
    private int memberCount;
    private int localActorNr;

    public XPBoostTracker() { }

    private void Start() { }
    private void UpdateMemberCount() { }
    private void UpdateBoostText() { }
    private void OnPlayerJoinOrLeave() { }
    private void OnDestroy() { }
}
