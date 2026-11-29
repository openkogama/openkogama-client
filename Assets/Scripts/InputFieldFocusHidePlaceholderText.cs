using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InputFieldFocusHidePlaceholderText : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField]
    private UnityEngine.UI.Text placeholderText;

    public InputFieldFocusHidePlaceholderText() { }

    public void OnSelect(BaseEventData data) { }
    public void OnDeselect(BaseEventData eventData) { }
}
