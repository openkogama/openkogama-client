using System;
using System.Collections.Generic;
using UnityEngine;

public class SayChatBubbleHandler : MonoBehaviour
{
    [SerializeField]
    private MeshRenderer sayChatBubble;
    private bool isActive;
    private bool isIndicatorActive;
    private int ownerActorNr;
    private string ownerActorName;
    private ChatAnchor chatAnchor;

    public ChatAnchor ChatAnchor { get => default; }

    public SayChatBubbleHandler() { }

    public void Initialize(int actorNr, ChatAnchor chatAnchor) { }
    public void Activate() { }
    public void Deactivate() { }
    private void OnSayChatMessageReceived(int actorNr, Dictionary<object, object> data) { }
    private void SetSayBubbleIndicatorVisibility(int actorNr, bool shouldBeVisible) { }
    private bool IsPlayerInHearingDistance() { return default; }
    private void Update() { }
    private void OnDestroy() { }
}
