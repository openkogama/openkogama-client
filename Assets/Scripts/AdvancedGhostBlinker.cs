using System;
using UnityEngine;

public class AdvancedGhostBlinker : BlinkerBase
{
    public Color blinkHealingColor;
    public Color blinkDamageColor;

    public AdvancedGhostBlinker() { }

    private new void Awake() { }
    public void Init(MeshFilter[] meshFilters) { }
}
