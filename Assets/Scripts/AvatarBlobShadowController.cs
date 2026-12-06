using System;
using UnityEngine;

[RequireComponent(typeof(Projector))]
public class AvatarBlobShadowController : MonoBehaviour
{
    private const float baseScale = 1f;
    public Projector blobProjector;
    private bool forceHidden;

    public bool ForceHidden { get => default; set { } }

    public AvatarBlobShadowController() { }

    private void Start() { }
    private void OnEnable() { }

    private void OnDisable()
    {
        blobProjector.enabled = false;
    }

    private void OnDestroy() { }

    public void ScaleShadow(float scale)
    {
        blobProjector.orthographicSize = baseScale * scale;
    }

    private void OnQualityLevelChanged(object value) { }
}
