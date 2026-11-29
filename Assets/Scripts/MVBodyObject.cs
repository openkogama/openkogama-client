using System;
using UnityEngine;

public class MVBodyObject : ObjectPrefab
{
    [SerializeField]
    private BoneAnimation boneAnimation;
    [SerializeField]
    private AvatarBlobShadowController avatarBlobShadowController;
    [SerializeField]
    private AvatarBlinker avatarBlinker;
    [SerializeField]
    private BodyData bodyData;

    public BoneAnimation BoneAnimation { get => default; }
    public AvatarBlobShadowController AvatarBlobShadowController { get => default; }
    public AvatarBlinker AvatarBlinker { get => default; }
    public BodyData BodyData { get => default; }

    public MVBodyObject() { }
}
