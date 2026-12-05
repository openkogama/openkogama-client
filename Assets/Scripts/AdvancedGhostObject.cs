using System;
using UnityEngine;

public class AdvancedGhostObject : ObjectPrefab
{
    [SerializeField]
    private AdvancedGhostTintObject tintObject;

    public TintObject TintObject => tintObject;

    public AdvancedGhostObject() { }

    protected void Reset()
    {
        tintObject = GetComponent<AdvancedGhostTintObject>();
    }

    protected override void OnValidate()
    {
    }
}
