using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class RespawnUIPlayButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private DeathUIController respawnUIController;

    public RespawnUIPlayButton() { }

    public void OnPointerDown(PointerEventData eventData) { }
}
