using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConfirmationPopup : MonoBehaviour
{
    private UnityAction<bool, ConfirmationPopup> resultCallback;
    [SerializeField]
    private UnityEngine.UI.Text text;
    [SerializeField]
    private UnityEngine.UI.Text header;
    [SerializeField]
    private UnityEngine.UI.Button okButton;
    [SerializeField]
    private UnityEngine.UI.Button cancelButton;
    [SerializeField]
    public bool hideAll;

    public ConfirmationPopup() { }

    public void Initialize(string text, UnityAction<bool, ConfirmationPopup> resultCallback, string header) { }
    public void Pop() { }
    private void Ok() { }
    private void Cancel() { }
}
