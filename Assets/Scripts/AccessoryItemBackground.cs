using System;
using UnityEngine;
using UnityEngine.UI;

public class AccessoryItemBackground : MonoBehaviour
{
    [SerializeField]
    private Image rarityImage;
    [SerializeField]
    private Image glowImage;
    [SerializeField]
    private Image backgroundRay;

    public AccessoryItemBackground() { }

    public void Initialize(AccessoryDataClient accessoryData) { }
}
