using System;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeathUIController : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text deathReason;
    [SerializeField]
    private NotificationFade fader;
    [SerializeField]
    private TierUnlockedPopupController tierUnlockedPopupControllerPrefab;
    [SerializeField]
    private DeathUIBoostMenuController boostMenuPrefab;
    [SerializeField]
    private ReviveUIHandler reviveHandler;
    [SerializeField]
    private TierOnDeathProgress tierOnDeathProgress;
    [SerializeField]
    private GameObject claimGoldRewardPopupPrefab;
    [SerializeField]
    private TierBoostStateHandler tierHandler;
    [SerializeField]
    private GameObject invisibleBlocker;
    [SerializeField]
    private GameObject deathMessageBar;
    private float waitTime;
    private bool isDeathBriefActive;

    public DeathUIController() { }

    private void Awake() { }
    private void Initialize() { }
    private void OnAvatarStateChanged(SpawnRoleModeType mode) { }
    private void EndDeathBriefing() { }
    private void Update() { }
    private void TierProgress() { }
    private void OnDestroy() { }
    private void ShowReviveMenu() { }
    private void ReboostNotClicked() { }
    private void ReviveNotClicked() { }
    private void NotReviving() { }
    private void OnFinishPreviewTier(bool openBoostMenu) { }
    private void OnDisable() { }
    private void ShowBoostMenu() { }
    private void OnFadeFinished() { }
    private void ShowTierUnlockedPopup(bool wasPurchased, bool wasTempUnlocked) { }
    private void OnTierUnlockedPop() { }
    private bool ShowingClaimGold() { return default; }
    private void ShowDeadmodeUI() { }
    private bool ShouldShowTierReward(GamePassTier tierToShow) { return default; }
    private void OnLocalAvatarSuicide() { }
    private string ExtractWeaponName(int dmgDealerActorNr, PlayerKilledByType damageType) { return default; }
    private void OnLocalPlayerKilled(int localPlayerActorNr, int dmgDealerActorNr, PlayerKilledByType damageType) { }
    private void SendCurrentProgressNotification() { }
    private void StartDeathBriefing(string deathText) { }
    private void OnRoundEnd(IWinningCondition winningCondition) { }
    public void OnPressPlay() { }
}
