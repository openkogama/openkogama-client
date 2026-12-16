using System;
using UnityEngine;

public class PlayModeOnlyStateMachine : FSMEntity
{
    private readonly MainCameraManager weCamera;
    private readonly GameObject gameObject;

    public MainCameraManager MainCameraManager => weCamera;
    public PlayModeOnlyEvent CurEvent => (PlayModeOnlyEvent)curEvent;
    public PlayModeOnlyEvent PrevEvent => (PlayModeOnlyEvent)prevEvent;
    public PlayModeOnlyEvent NextEvent => (PlayModeOnlyEvent)nextEvent;
    public GameObject GameObject => gameObject;

    public PlayModeOnlyStateMachine(GameObject gameObject)
    {
        this.gameObject = gameObject;
        weCamera = MVGameControllerBase.MainCameraManager;
        transitionTable = new PlayModeOnlyStateTransitionTable();
    }

    public override void Update()
    {
        base.Update();
    }
}
