using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectTeamButton : MonoBehaviour
{
    [SerializeField]
    private GameObject button;
    [SerializeField]
    private TeamMenu teamMenuPrefab;

    public SelectTeamButton() { }

    private void Start() { }
    public void ShowTeamMenu() { }
}
