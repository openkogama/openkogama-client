using System;
using UnityEngine;

public class GameCoinDisplayObject : MonoBehaviour
{
    [SerializeField]
    private TextMesh textMesh1;
    [SerializeField]
    private TextMesh textMesh2;
    [SerializeField]
    private GameObject coinMesh;

    public GameCoinDisplayObject() { }

    public void SetAmount(int amount) { }
    public void Destroy() { }
    public void SetScale(Vector3 size) { }
}
