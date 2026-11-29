using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TeamSelectButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private Image buttonImage;
    [SerializeField]
    private UnityEngine.UI.Text teamName;
    [SerializeField]
    private UnityEngine.UI.Text playerCountText;
    [SerializeField]
    private UnityEngine.UI.Text friendCountText;
    [SerializeField]
    private GameObject friendIcon;
    private TeamData teamData;
    private UnityAction<MVTeam> OnTeamSelected;

    public TeamSelectButton() { }

    public void Initialize(TeamData teamData, UnityAction<MVTeam> OnTeamSelected) { }
    public void OnPointerDown(PointerEventData eventData) { }
    private void StartPlaying() { }
}
