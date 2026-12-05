using System;
using UnityEngine;
using UnityEngine.UI;

public class FirstTimeSystemGetPublishLevelRequired : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text levelRequired;

    public FirstTimeSystemGetPublishLevelRequired() { }

    private void Start()
    {
        levelRequired.text = string.Format(levelRequired.text, MVGameControllerBase.Game.PublishLevel);
    }
}
