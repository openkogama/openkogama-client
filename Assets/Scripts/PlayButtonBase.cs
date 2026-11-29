using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayButtonBase : MonoBehaviour
{
    [SerializeField]
    private Image countdownFill;
    [SerializeField]
    protected bool shouldPop;

    public PlayButtonBase() { }

    protected void UpdateButton() { }
    protected virtual void StartPlaying() { }
    protected virtual void OnCountDownEnd() { }
}
