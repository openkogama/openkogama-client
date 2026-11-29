using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BundleErrorPopUp : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text header;
    [SerializeField]
    private UnityEngine.UI.Text buttonText;
    private UnityAction<bool> resultCallback;

    public BundleErrorPopUp() { }

    public void Initialize(UnityAction<bool> resultCallback, string header, string buttonText) { }
    public void OnButtonPressed() { }
    public void OnExit() { }
}
