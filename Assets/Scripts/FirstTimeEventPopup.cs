using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FirstTimeEventPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button skipButton;
    [SerializeField]
    private FirstTimeFadeHandler fader;

    public FirstTimeEventPopup() { }

    public void FadeIn() { }
    public void StartFade(Action<GameObject> finishedAction) { }
    public void StartFadeWithSelfPop() { }
    private void PopSelf(GameObject popupGameObject) { }
    public void SetSkippable(bool skipAllowed) { }
}
