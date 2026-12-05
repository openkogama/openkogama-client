using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class MouseModifier : SizeModifier
{
    public override AvatarModifierPackageType ModifierType => AvatarModifierPackageType.Shrunken;

    public MouseModifier() { }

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
        Object.Destroy(gameObject);
    }
}
