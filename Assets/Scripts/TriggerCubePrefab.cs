using System;
using UnityEngine;

public class TriggerCubePrefab : ObjectPrefab
{
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private TriggerCubeTintObject tintObject;

    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public TriggerCubeTintObject TintObject { get => default; }

    public TriggerCubePrefab() { }

    public void SetScale(Vector3 scale) { }
    protected override void OnValidate() { }
}
