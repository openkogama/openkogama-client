using System;
using UnityEngine;
using UnityEngine.UI;

public class FirstTimeEventMessage : MonoBehaviour
{
    [SerializeField]
    private FirstTimeFadeHandler fader;
    [SerializeField]
    private UnityEngine.UI.Text message;

    public FirstTimeEventMessage() { }

    public void FadeIn() { }
    public void FadeOut(Action<GameObject> onFinished) { }
    public void SetText(string messageText) { }
}
