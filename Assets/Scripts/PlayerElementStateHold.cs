using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerElementStateHold : MonoBehaviour
{
    [SerializeField]
    private Image pendingFriendship;
    [SerializeField]
    private Image localPlayerImage;

    public PlayerElementStateHold() { }

    public void Initialize(MVPlayer player, Friend friend) { }
}
