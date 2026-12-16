using System;

public class PMOStateBase : IState
{
    protected PlayModeOnlyEvent stateType;
    private readonly ILogger logger;

    public PMOStateBase()
    {
        logger = LoggerManager.Instance.GetLogger(GetType());
    }

    public void SetStateType(PlayModeOnlyEvent stateTypeEvent)
    {
        stateType = stateTypeEvent;
    }

    public virtual void Enter(PlayModeOnlyStateMachine psm)
    {
        logger.Log("Enter " + stateType);
    }

    public virtual void Execute(PlayModeOnlyStateMachine psm)
    {
    }

    public virtual void Exit(PlayModeOnlyStateMachine psm)
    {
    }

    public void Enter(FSMEntity e)
    {
        Enter((PlayModeOnlyStateMachine)e);
    }

    public void Execute(FSMEntity e)
    {
        Execute((PlayModeOnlyStateMachine)e);
    }

    public void Exit(FSMEntity e)
    {
        Exit((PlayModeOnlyStateMachine)e);
    }
}
