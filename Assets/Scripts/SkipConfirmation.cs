using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkipConfirmation : MonoBehaviour
{
    [SerializeField]
    private PopElement popElement;
    [SerializeField]
    private ConfirmationPopup popup;

    public SkipConfirmation() { }

    public void CreateConfirmationPopup() { }
    private void HandleResult(bool confirmed, ConfirmationPopup popup) { }
}
