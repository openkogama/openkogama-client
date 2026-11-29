using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TeamMenuQuadrant : MonoBehaviour
{
    private TeamData teamData;
    [SerializeField]
    private UnityEngine.UI.Text players;
    [SerializeField]
    private UnityEngine.UI.Text score;
    [SerializeField]
    private Image header;
    [SerializeField]
    private Image buttonImage;
    [SerializeField]
    private Image teamImage;

    public TeamMenuQuadrant() { }

    public void Initialize(TeamData teamData) { }
    public void TeamSelected() { }
}
