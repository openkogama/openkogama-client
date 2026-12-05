using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DeathUIPlayButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private DeathUIController deathUIController;

    public DeathUIPlayButton() { }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            deathUIController.OnPressPlay();
        }
    }
}
