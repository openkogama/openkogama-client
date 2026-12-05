using System;
using System.Collections.Generic;

internal abstract class EditorStateTransitionTableBase : StateTransitionTable
{
    protected EditorStateTransitionTableBase() { }

    protected void SetStateTypes()
    {
        foreach (KeyValuePair<object, IState> item in table)
        {
            ESStateBase eSStateBase = (ESStateBase)item.Value;
            eSStateBase.SetStateType((EditorEvent)item.Key);
        }
    }
}
