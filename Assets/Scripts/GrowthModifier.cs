using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class GrowthModifier : SizeModifier
{
    public override AvatarModifierPackageType ModifierType => AvatarModifierPackageType.Enlarged;

    public GrowthModifier() { }

    private void Update()
    {
        if (!isDeactivating)
        {
            Unstablize();
        }
    }

    protected override void Scale() { }
    protected override void UnScale() { }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (owner != null)
        {
            if (isDeactivating)
            {
                owner.mvAvatar.Scale = defaultScale;
                Destroy();
            }
            else
            {
                owner.mvAvatar.Scale = defaultScale * sizeModifier;
            }
        }
    }

    private void Destroy()
    {
        owner.mvAvatar.Scale = defaultScale;
        if (owner.mvAvatar is MVAvatarLocal mVAvatarLocal)
        {
            mVAvatarLocal.RigidBody.GetComponent<AvatarMotor>().GetSizeState.ScaleChanged();
        }
        Object.Destroy(gameObject);
    }
}
