using System;
using System.Collections.Generic;

public class FSMEntity
{
    public object prevEvent;
    public object curEvent;
    public object nextEvent;
    protected StateTransitionTable transitionTable;
    protected IState currentState;
    protected string stateName;
    protected Dictionary<object, object> data;
    private bool clearStack;
    private Stack<EditorEvent> stateStack;
    protected bool lockState;

    public Dictionary<object, object> Data { get => default; }
    public bool LockState { get => default; set { } }
    public IState CurState { get => default; }
    public object Event { set { } }

    public FSMEntity() { }

    public virtual void Update() { }
    public void PushState(EditorEvent nextState) { }
    public void PushState(EditorEvent nextState, EditorEvent overridePushState) { }
    public bool PopState() { return default; }
    public void ClearStateStack() { }
}
