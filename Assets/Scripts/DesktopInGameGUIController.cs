using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class DesktopInGameGUIController : MonoBehaviour
{
    [SerializeField]
    private Transform levelBadgeParentTransform;
    [SerializeField]
    private ShowUse3D use3DPrefab;
    [SerializeField]
    private CrossHair crossHair;
    [SerializeField]
    private Image logo;
    [SerializeField]
    private LevelBadge levelBadge;
    [SerializeField]
    private GameObject leaveEditPlayModeButton;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private ShowUse use;
    private Dictionary<EmbeddedSite, string> logoToPathMap;

    public DesktopInGameGUIController() { }

    public void Initialize() { }
    private void StreamingAssetCallback(UnityWebRequest www) { }
    public void ShowEUseIcon(ShowUseOption option, int woID = 0) { }
    public void HideEUseIcon() { }
    public IGUICrossHair GetCrossHair() { return default; }
    private void OnDestroy() { }
}
