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

    public void Close()
    {
        UnityAction<bool, ConfirmationPopup> quit = (bool confirmation, ConfirmationPopup popup) =>
        {
            if (confirmation)
            {
                MVGameControllerBase.ApplicationQuit(null);
            }
            popup.Pop();
        };
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IModalPopupCreator x, BaseEventData y) =>
        {
            x.Create(TM._("Quit game?"), quit, string.Empty);
        });
    }
}
