using System;
using UnityEngine;

public class AvatarSound : MonoBehaviour
{
    [SerializeField]
    private StreamedAudioClipManual parkourAudioManual;
    [SerializeField]
    private StreamedAudioClipManual bouncyAudioManual;

    public AvatarSound() { }

    public void HandleWallJump() { }
    public void HandleActiveBounce() { }
}
