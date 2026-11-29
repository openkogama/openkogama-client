using System;
using UnityEngine;
using UnityEngine.UI;

public class WinningConditionAndroid : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text limit;
    [SerializeField]
    private UnityEngine.UI.Text additionalInfo;
    [SerializeField]
    private GameObject infoBG;
    [SerializeField]
    private Image image;

    public WinningConditionAndroid() { }

    public void SetSprite(Sprite sprite) { }
    public void SetAdditionalInformation(string info) { }
    public void SetLimit(int limit) { }
    public void HideLimit() { }
}
