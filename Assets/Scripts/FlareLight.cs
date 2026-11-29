using System;
using UnityEngine;

public class FlareLight : MonoBehaviour
{
    [SerializeField]
    private Light light;
    [SerializeField]
    private LensFlare lensFlare;

    public Light Light { get => default; }
    public LensFlare LensFlare { get => default; }

    public FlareLight() { }

    protected void OnEnable() { }
    protected void OnDisable() { }
    private void SetEnabled(bool b) { }
    protected void Reset() { }
}
