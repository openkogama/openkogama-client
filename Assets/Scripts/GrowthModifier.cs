using System;

public class GrowthModifier : SizeModifier
{
    public override AvatarModifierPackageType ModifierType { get => default; }

    public GrowthModifier() { }

    private void Update() { }
    protected override void Scale() { }
    protected override void UnScale() { }
    private void OnDisable() { }
    private void Destroy() { }
}
