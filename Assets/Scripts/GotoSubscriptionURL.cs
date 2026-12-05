using System;
using UnityEngine;

public class GotoSubscriptionURL : MonoBehaviour
{
    public GotoSubscriptionURL() { }

    public void OnGotoSubscription()
    {
        BrowserCommGotoRequests.GotoEliteUpgrade(newTab: true);
    }
}
