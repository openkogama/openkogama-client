using System;
using UnityEngine;

public class AvatarAccessoryBackAccessories : AvatarAccessory
{
    private Transform attachPosTfm;
    private AccessoryBackAccessoriesSettings wingSettings;

    public override bool HasAttachmentPoint { get => default; }
    public AccessoryBackAccessoriesSettings WingSettings { get => default; }
    public override AccessorySettings AccessorySettings { get => default; }
    public override Vector3 AttachmentPointWorldPos { get => default; }

    public AvatarAccessoryBackAccessories() { }

    protected override void Awake() { }
}
