using System;
using BuildSystem;
using UnityEngine;
using UnityEngine.UI;

public class VersionTextSetter : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text textObject;

    public VersionTextSetter() { }

    protected void Start()
    {
        SetText();
    }

    private void SetText()
    {
        textObject.text = GameBuildSettings.ReleaseName + "\nv. " + GameBuildSettings.VersionStringNoBuild;
    }
}
