using System;
using UnityEngine;

public class AvatarWaterRippleEffect : WaterSplashComponent
{
    [Header("AirBubbles")]
    [SerializeField]
    private ParticleSystem airBubbleParticlesPrefab;
    [SerializeField]
    private Vector3 airBubbleOffset;
    [Header("Dependencies")]
    [SerializeField]
    private Avatar avatar;
    private ParticleSystem airBubbleParticles;
    private GameObject airBubbleCollitionPlane;
    private bool isInitialized;

    private float AvatarHeight { get => default; }

    public AvatarWaterRippleEffect() { }

    public override void Initialize(IMovable obj) { }
    protected override void Update() { }
}
