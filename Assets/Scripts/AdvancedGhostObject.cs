using System;
using UnityEngine;

public class AdvancedGhostObject : ObjectPrefab
{
    [SerializeField]
    private AdvancedGhostTintObject tintObject;

    public TintObject TintObject { get => default; }

    public AdvancedGhostObject() { }

    protected void Reset() { }
    protected override void OnValidate() { }
}
