using System;

public class MouseModifier : SizeModifier
{
    public override AvatarModifierPackageType ModifierType { get => default; }

    public MouseModifier() { }

    private void Update() { }
    protected override void Scale() { }
    protected override void UnScale() { }
    private void OnDisable() { }
    private void Destroy() { }
}
