using System;
using UnityEngine;
using UnityEngine.Networking;

public class LevelDisplayCube : MonoBehaviour
{
    public GameObject cube;
    private Texture2D badgeTextureAsset;
    private bool waitingForBadgeTexture;
    private Renderer[] renderers;

    public Renderer[] Renderers { get => default; }

    public LevelDisplayCube() { }

    public void Initialize() { }
    public void SetAmount(int levelAmount) { }
    private void OnBadgeTextureReceived(UnityWebRequest www) { }
    public void Destroy() { }
    public void SetScale(Vector3 size) { }
}
