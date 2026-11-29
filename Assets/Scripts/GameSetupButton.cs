using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameSetupButton : MonoBehaviour
{
    [SerializeField]
    private GamePassesTextBubble OnActivatedToolTip;
    [SerializeField]
    private GameSetupMenu gameSetupMenuPrefab;
    private bool isTiersActivated;

    public GameSetupButton() { }

    public void ShowGameSetupMenu() { }
    private void Start() { }
    private void OnDestroy() { }
    private void OnProgressionUpdate() { }
}
