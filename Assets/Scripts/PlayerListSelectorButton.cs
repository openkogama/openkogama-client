using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.UI;

public class PlayerListSelectorButton : MonoBehaviour
{
    [SerializeField]
    private Image buttonImage;
    [SerializeField]
    public UnityEngine.UI.Button button;
    [SerializeField]
    private UnityEngine.UI.Text playerCount;
    [SerializeField]
    private UnityEngine.UI.Text score;
    [SerializeField]
    private Image teamImage;

    public PlayerListSelectorButton() { }

    public void Initialize(MVTeam team) { }
}
