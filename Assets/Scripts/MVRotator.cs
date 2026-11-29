using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class MVRotator : MVMovable
{
    protected CullingSubscriberBase cullingSubscriberBase;
    private static HashSet<MVRotator> selectedRotators;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public Vector3 InitAngularVelocity { get; private set; }
    private MVWorldObjectClientManager WOCM { get => default; }
    public bool Horizontal { get => default; }
    public bool Vertical { get => default; }
    public override Vector3 WorldPivot { get => default; }

    public MVRotator(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }
    static MVRotator() { }

    public override void Initialize() { }
    private void SetupCulling() { }
    private void OnPositionChanged(object sender, PositionChangedEventArgs positionChangedEventArgs) { }
    private void SetupCullingSphere() { }
    private void Changed(CubeModelChangedEventArgs cubeModelChangedEventArgs) { }
    private void OnStateChanged(CullingGroupEvent cullingGroupEvent) { }
    protected override void OnSelectedChanged(bool selected) { }
    private void MVCubeModelBase_BeingEditedChanged(object sender, EditStateEventArgs e) { }
    private void WorldObjectClient_SelectedChangedHandler(object sender, SelectedEventArgs e) { }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public override void Destroy() { }
    public override void SetWorldObjectToPurchased() { }
    public override void AddPreviewBox() { }
}
