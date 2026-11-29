using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCurrentGoldAmountTracker : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text goldAmount;

    public PlayerCurrentGoldAmountTracker() { }

    private void Start() { }
    private void RefreshGoldAmount() { }
    private void OnDestroy() { }
}
