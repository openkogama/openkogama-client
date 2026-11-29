using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AvatarPurchasePopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text avatarGoldCost;
    [SerializeField]
    private RawImage avatarImage;
    private AvatarRepositoryItem item;

    public AvatarPurchasePopup() { }

    public void Initialize(RawImage image, AvatarRepositoryItem item) { }
    public void OnPurchaseClicked() { }
}
