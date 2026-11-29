using System;
using System.Collections.Generic;

public abstract class StateTransitionTable
{
    protected Dictionary<object, IState> table;

    protected StateTransitionTable() { }

    public void SetState(object evt, IState state) { }
    public IState GetState(object evt) { return default; }
}
