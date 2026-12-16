using System;
using Assets.Scripts.ProfileSettings;
using MV.WorldObject.MetaData;
using UnityEngine;

[RequireComponent(typeof(Projector))]
public class AvatarBlobShadowController : MonoBehaviour
{
    private const float baseScale = 1f;
    public Projector blobProjector;
    private bool forceHidden;

    public bool ForceHidden
    {
        get
        {
            return forceHidden;
        }
        set
        {
            forceHidden = value;
            OnQualityLevelChanged(ProfileSettingsManager.LightQualityLevel);
        }
    }

    public AvatarBlobShadowController() { }

    private void Start()
    {
        ProfileSettingsManager.ProfileSettingsChanged[ProfileSettingKey.LightQuality] = (Action<object>)Delegate.Combine(ProfileSettingsManager.ProfileSettingsChanged[ProfileSettingKey.LightQuality], new Action<object>(OnQualityLevelChanged));
        OnQualityLevelChanged(ProfileSettingsManager.LightQualityLevel);
        forceHidden = false;
    }

    private void OnEnable()
    {
        OnQualityLevelChanged(ProfileSettingsManager.LightQualityLevel);
    }

    private void OnDisable()
    {
        blobProjector.enabled = false;
    }

    private void OnDestroy()
    {
        ProfileSettingsManager.ProfileSettingsChanged[ProfileSettingKey.LightQuality] = (Action<object>)Delegate.Remove(ProfileSettingsManager.ProfileSettingsChanged[ProfileSettingKey.LightQuality], new Action<object>(OnQualityLevelChanged));
    }

    public void ScaleShadow(float scale)
    {
        blobProjector.orthographicSize = baseScale * scale;
    }

    private void OnQualityLevelChanged(object value)
    {
        if (forceHidden)
        {
            blobProjector.enabled = false;
            return;
        }
        switch ((LightingQualityLevel)value)
        {
        case LightingQualityLevel.Low:
            blobProjector.enabled = true;
            break;
        case LightingQualityLevel.Medium:
        case LightingQualityLevel.High:
            blobProjector.enabled = false;
            break;
        }
    }
}
