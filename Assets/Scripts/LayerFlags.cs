using System;

[Flags]
public enum LayerFlags
{
    Default = 1,
    TransparentFX = 2,
    IgnoreRaycast = 4,
    Water = 16,
    CamRotateTarget = 256,
    Selected = 512,
    GUI = 1024,
    Logic = 2048,
    Player = 4096,
    Preview = 8192,
    LogicSelected = 16384,
    UIItems = 32768,
    UXElement = 65536,
    HudObjects = 131072,
    Hidden = 262144,
    PlayerSelected = 524288,
    UXElementSecondary = 1048576
}
