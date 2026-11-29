using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.UI;

public class TeamTab : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text playerCount;
    [SerializeField]
    private UnityEngine.UI.Text score;
    [SerializeField]
    private Image teamImage;
    [SerializeField]
    private List<Image> darkTeamColoredImages;
    [SerializeField]
    private List<Image> teamColoredImages;

    public TeamTab() { }

    public void Initialize(MVTeam team, GameStatCounterType statToDisplay) { }
}
