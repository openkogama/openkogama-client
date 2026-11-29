using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class JoinStatusInfo : MonoBehaviour
{
    private MVEventCodes prevGameState;
    private MVConnState prevConnState;
    private static readonly HashSet<MVEventCodes> createGameSnapshotEvents;

    public JoinStatusInfo() { }
    static JoinStatusInfo() { }

    protected void Update() { }
}
