using System;

public interface IPlayModeUI
{
    Action<bool> IsPausedStateChange { get; set; }
    Action<ChatConsoleMode> IsChatConsoleStateChange { get; set; }
    bool IsInPauseMenu { get; set; }
    bool IsInLobby { get; set; }
    bool IsDying { get; set; }

    void ShowEUseIcon(ShowUseOption option, int woId = 0);
    void HideEUseIcon();
    IGUICrossHair GetCrossHair();
}
