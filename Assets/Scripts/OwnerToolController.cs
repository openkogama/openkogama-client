using System;
using UnityEngine;
using UnityEngine.UI;

public class OwnerToolController : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text playerName;
    [SerializeField]
    private UnityEngine.UI.Text text;

    public OwnerToolController() { }

    public void Initialize(string playerNameString) { }
    public void OnKickClicked() { }
    private static MVPlayer GetPlayer(string userName) { return default; }
}
