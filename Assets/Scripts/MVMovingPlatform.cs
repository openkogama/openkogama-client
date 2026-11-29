using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class MVMovingPlatform : MVMovable
{
    private MVMovingPlatformNode start;
    private MVMovingPlatformNode end;

    public MVMovingPlatformNode Start { get => default; }
    public MVMovingPlatformNode End { get => default; }
    protected override Vector3 WorldVelocity { get => default; }

    public MVMovingPlatform(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public void OnStateChanged(CullingGroupEvent cullingGroupEvent) { }
    public void MoveBetweenNodes(MVMovingPlatformNode start, MVMovingPlatformNode end) { }
    public void RecalculateMovement() { }
    private void MVCubeModelBase_BeingEditedChanged(object sender, EditStateEventArgs e) { }
    protected override void OnSelectedChanged(bool selected) { }
}
