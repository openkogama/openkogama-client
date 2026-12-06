using System;

public struct LodData
{
    public float activateDistance;
    public bool isVisible;
    public bool shadows;

    public LodData(float activateDistance, bool isVisible, bool shadows)
    {
        this.activateDistance = activateDistance;
        this.isVisible = isVisible;
        this.shadows = shadows;
    }
}
