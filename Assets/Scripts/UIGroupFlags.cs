using System;

[Flags]
public enum UIGroupFlags
{
    None = 0,
    Default = 1,
    GameObjectUI = 2,
    InventoryUI = 4,
    InventoryUISubMenu = 8,
    GameObjectUISubMenu = 16,
    Popup = 32,
    Effect = 64,
    MainUI = 128,
    StackBottom = 256
}
