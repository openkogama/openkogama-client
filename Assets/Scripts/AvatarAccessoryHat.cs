using System;
using UnityEngine;

public class AvatarAccessoryHat : AvatarAccessory
{
    private Transform attachPosTfm;
    private AccessoryHatSettings hatSettings;

    public override bool HasAttachmentPoint { get => default; }
    public AccessoryHatSettings HatSettings { get => default; }
    public override AccessorySettings AccessorySettings { get => default; }
    public override Vector3 AttachmentPointWorldPos { get => default; }

    public AvatarAccessoryHat() { }

    protected override void Awake() { }
}
