using System;
using UnityEngine;

public class AvatarLocalBuildMode : MonoBehaviour
{
    [SerializeField]
    private AvatarCamerasDesktopBuildMode avatarCamerasDesktopPrefab;
    private AvatarCamerasDesktopBuildMode avatarCamerasDesktop;
    [SerializeField]
    private AvatarEnabledChangeHandler enabledChangeHandler;

    public AvatarEnabledChangeHandler EnabledChangeHandler { get => default; }
    public AvatarCamerasDesktopBuildMode AvatarCamerasDesktopBuildMode { get => default; }

    public AvatarLocalBuildMode() { }

    public void Initialize(MVBuildModeAvatarLocal buildModeAvatar) { }
    public void Activate() { }
}
