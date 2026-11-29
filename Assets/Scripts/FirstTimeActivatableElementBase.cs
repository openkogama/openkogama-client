using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class FirstTimeActivatableElementBase : FirstTimeEventHandler, IActivatableFirstTimeUiElement, IFirstTimeEventSkip
{
    protected bool isRegistered;
    [SerializeField]
    private SoundStyle onShowSound;
    [SerializeField]
    private FirstTimeEvent prerequisiteEvent;
    [SerializeField]
    private int priority;
    [SerializeField]
    private MVGameMode eventAllowedForMode;
    [SerializeField]
    private bool eventAllowedInAnyMode;
    [SerializeField]
    protected float delayBeforeShown;
    [SerializeField]
    [Tooltip("Set false to avoid checking for blocking elements in the stack.")]
    private bool checkForStackBlocking;
    private bool waitingForDelay;

    public FirstTimeEvent FirstTimeEvent { get => default; }
    public FirstTimeEvent PrerequisiteEvent { get => default; }
    public int Priority { get => default; }
    public bool IsRegistered { get => default; }
    protected bool IsEventAllowedInMode { get => default; }
    public abstract bool CanShow { get; }
    public bool IsShowing { get; private set; }
    protected bool IsBlocked { get => default; }

    protected FirstTimeActivatableElementBase() { }

    public void Show() { }
    private IEnumerator ShowDelay() { return default; }
    private void DoShow() { }
    public virtual void OnShow() { }
    public virtual void OnActivate() { }
    protected virtual void OnEnable() { }
    protected virtual void OnDisable() { }
    protected virtual void Start() { }
    protected virtual void OnFirstTimeState(FirstTimeState firstTimeState, FirstTimeEvent latestFirstTimeEvent) { }
    protected virtual void OnDestroy() { }
    protected void UnRegister() { }
    public void SkipEvent() { }
}
