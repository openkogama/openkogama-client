using System;
using UnityEngine;

public abstract class BulletImpactVisualizer : MonoBehaviour, IBulletImpactVisualizer
{
    protected BulletImpactVisualizer() { }

    public abstract void VisualizeBulletImpact(VoxelHit voxelHit, Ray lineOfFire, int shooterActorNumber, float damage);
}
