using System;
using UnityEngine;

[AddComponentMenu("KoGaMa/AvatarAccessories/Particles")]
public class AccessoryParticlesSettings : AccessorySettings
{
    public bool useEmissionMovement;
    public float EmitRateNormal;
    public float EmitRateMoving;

    public AccessoryParticlesSettings() { }
}
