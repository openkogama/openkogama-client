using System;

[Flags]
public enum IgnoreInputTypes
{
    None = 0,
    MouseMovement = 1,
    MouseLeft = 2,
    MouseRight = 4,
    MouseScroll = 8,
    Keys = 16,
    Avatar = 32,
    AvatarIgnoreY = 64
}
