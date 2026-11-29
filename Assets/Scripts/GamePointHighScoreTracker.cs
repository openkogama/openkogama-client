using System;
using UnityEngine;
using UnityEngine.UI;

public class GamePointHighScoreTracker : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text gamePointHighScoreAmountText;

    public GamePointHighScoreTracker() { }

    private void Start() { }
    private void OnDestroy() { }
    private void UpdateHighScoreText() { }
    private void OnPlayerPlanetDataUpdated() { }
}
