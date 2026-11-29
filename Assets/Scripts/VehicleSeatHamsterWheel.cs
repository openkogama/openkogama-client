using System;
using UnityEngine;

public class VehicleSeatHamsterWheel : VehicleSeatBase
{
    private GameObject newParent;
    private Transform oldParent;
    private Vector3 oldLocalPos;

    public VehicleSeatHamsterWheel() { }

    public override void Attach(MVAvatar avatar) { }
    public override void Detach(MVAvatar avatar) { }
}
