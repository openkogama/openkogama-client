using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouristPromotionDesktop : TouristPromotion
{
    [SerializeField]
    private GameObject visitKogamaPopupPrefab;
    [SerializeField]
    private GameObject redirectButton;
    [SerializeField]
    private UnityEngine.UI.Text redirectButtonURLText;
    [SerializeField]
    private GameObject goToKogamaPopupPrefab;
    [SerializeField]
    private GameObject signupButton;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;

    public TouristPromotionDesktop() { }

    protected override void Start() { }
    public void SignupCallback() { }
    public void LoginCallback() { }
    public void KogamaRedirect() { }
    public override void OnContinueClicked() { }
    private void ShowGoToKogamaPopup() { }
    private void OnWinningConditionFulfilled(IWinningCondition winningCondition) { }
    private void OnDestroy() { }
}
