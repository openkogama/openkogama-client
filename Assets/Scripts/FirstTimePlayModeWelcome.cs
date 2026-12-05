using System;
using UnityEngine;
using UnityEngine.UI;

public class FirstTimePlayModeWelcome : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text welcomeText;

    public FirstTimePlayModeWelcome() { }

    private void Start()
    {
        string text = TM._("Welcome:");
        text = text + " " + MVGameControllerBase.Game.LocalPlayer.UserProfileData.UserName;
        welcomeText.text = text;
    }
}
