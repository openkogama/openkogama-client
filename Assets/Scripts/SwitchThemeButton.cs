using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class SwitchThemeButton : MonoBehaviour
{
    [SerializeField]
    private GameObject levelReq;
    [SerializeField]
    private RawImage levelReqImage;
    [SerializeField]
    private GameObject priceTag;
    [SerializeField]
    private UnityEngine.UI.Text priceTagNumber;
    [SerializeField]
    private GameObject memberUI;
    [SerializeField]
    private UnityEngine.UI.Button button;
    private Texture2D levelRequirementTextureAsset;

    public UnityEngine.UI.Button Button { get => default; }
    private int LevelRequirement { set { } }
    private int GoldRequirement { set { } }

    public SwitchThemeButton() { }

    public void Initialize(int levelRequirement, int goldReq) { }
    private void OnLevelTextureReceived(UnityWebRequest www) { }
    protected void OnDestroy() { }
    protected void Reset() { }
}
