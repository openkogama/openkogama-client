using System;
using UnityEngine;

public class VehicleBlinker : BlinkerBase
{
    [SerializeField]
    private Color blinkDamageColor;
    [SerializeField]
    private Color blinkHealingColor;
    [SerializeField]
    private Color blinkAboutToExpireColor;

    public VehicleBlinker() { }

    private new void Awake() { }
    public void Init(MeshFilter[] meshFilters) { }
}
