using System;
using UnityEngine;

public class AvatarSound : MonoBehaviour
{
    [SerializeField]
    private StreamedAudioClipManual parkourAudioManual;
    [SerializeField]
    private StreamedAudioClipManual bouncyAudioManual;

    public AvatarSound() { }

    public void HandleWallJump()
    {
        MVGameControllerBase.AudioManager.Play("Parkeur jump", soundTouchParkeur, transform.position, 0.3f, SoundRangeDistance.Short);
    }

    public void HandleActiveBounce()
    {
        MVGameControllerBase.AudioManager.Play("Bounchy jump", soundTouchBouncy, transform.position, 0.3f, SoundRangeDistance.Short);
    }
}
