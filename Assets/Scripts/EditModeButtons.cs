using System;
using UnityEngine;

public class EditModeButtons : MonoBehaviour
{
    [SerializeField]
    private RectTransform editMoveFast;

    public EditModeButtons() { }

    private void ShowEditUI()
    {
        if (!editMoveFast.gameObject.activeSelf)
        {
            editMoveFast.gameObject.SetActive(value: true);
        }
    }

    private void HideEditUI()
    {
        if (editMoveFast.gameObject.activeSelf)
        {
            editMoveFast.gameObject.SetActive(value: false);
        }
    }
}
