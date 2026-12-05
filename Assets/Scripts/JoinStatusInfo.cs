using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class JoinStatusInfo : MonoBehaviour
{
    private MVEventCodes prevGameState = MVEventCodes.AddObjectLink;
    private MVConnState prevConnState;
    private static readonly HashSet<MVEventCodes> createGameSnapshotEvents = new HashSet<MVEventCodes>
    {
        MVEventCodes.SetupUserAvatarEdit,
        MVEventCodes.SetupUserBuildMode,
        MVEventCodes.SetupUserPlayMode
    };

    public JoinStatusInfo() { }
    static JoinStatusInfo() { }

    protected void Update() { }
}
