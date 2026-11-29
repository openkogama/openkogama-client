using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class CloseApp : MonoBehaviour
{
    [SerializeField]
    private ConfirmationPopup closeAppPopupPrefab;
    [SerializeField]
    private bool hideEmbeddedWebgl;

    public CloseApp() { }

    public void ResetGame() { }
    public void Close() { }
}
