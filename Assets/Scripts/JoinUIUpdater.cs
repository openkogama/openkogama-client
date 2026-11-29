using System;
using System.Collections.Generic;
using MV.Common;

public static class JoinUIUpdater
{
    public static Queue<MVEventCodes> JoinEventCodes;
    private static MVEventCodes latestJoinEvent;

    static JoinUIUpdater() { }

    public static void UpdateJoinStateForUI(MVEventCodes eventCode) { }
}
