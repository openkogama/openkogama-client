using System;
using System.Collections.Generic;

public class PlayModeOnlyStateTransitionTable : StateTransitionTable
{
    public PlayModeOnlyStateTransitionTable()
    {
        table.Add(PlayModeOnlyEvent.PMOObserve, new PMOObserve());
        table.Add(PlayModeOnlyEvent.PMOWaitForPlayModeAvatar, new PMOWaitForPlayModeAvatar());
        table.Add(PlayModeOnlyEvent.PMOWaitForBuildModeAvatar, new PMOWaitForBuildModeAvatar());
        table.Add(PlayModeOnlyEvent.PMOWalkMode, new PMOWalkMode());
        SetStateTypes();
    }

    private void SetStateTypes()
    {
        foreach (KeyValuePair<object, IState> item in table)
        {
            ((PMOStateBase)item.Value).SetStateType((PlayModeOnlyEvent)item.Key);
        }
    }
}
