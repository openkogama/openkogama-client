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

    private void Start()
    {
        MVQualitySettings.onQualityLevelChanged = (MVQualitySettings.OnQualityLevedChanged)Delegate.Combine(MVQualitySettings.onQualityLevelChanged, new MVQualitySettings.OnQualityLevedChanged(OnQualityLevelChanged));
        OnQualityLevelChanged(MVQualitySettings.CurrentLevel);
    }

    private void OnEnable()
    {
        OnQualityLevelChanged(MVQualitySettings.CurrentLevel);
    }

    private void OnDisable()
    {
        blobProjector.enabled = false;
    }

    private void OnDestroy()
    {
        MVQualitySettings.onQualityLevelChanged = (MVQualitySettings.OnQualityLevedChanged)Delegate.Remove(MVQualitySettings.onQualityLevelChanged, new MVQualitySettings.OnQualityLevedChanged(OnQualityLevelChanged));
    }

    public void ScaleShadow(float scale)
    {
        blobProjector.orthographicSize = baseScale * scale;
    }

    private void OnQualityLevelChanged(object value) { }
}
