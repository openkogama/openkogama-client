using System;
using UnityEngine;

public class PlayModeOnlyStateMachine : FSMEntity
{
    private readonly MainCameraManager weCamera;
    private readonly GameObject gameObject;

    public MainCameraManager MainCameraManager { get => default; }
    public PlayModeOnlyEvent CurEvent { get => default; }
    public PlayModeOnlyEvent PrevEvent { get => default; }
    public PlayModeOnlyEvent NextEvent { get => default; }
    public GameObject GameObject { get => default; }

    public PlayModeOnlyStateMachine(GameObject gameObject)
    {
        this.gameObject = gameObject;
        weCamera = MVGameControllerBase.MainCameraManager;
        transitionTable = new PlayModeOnlyStateTransitionTable();
    }

    public override void Update() { }
}
