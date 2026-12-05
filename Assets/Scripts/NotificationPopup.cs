using System;
using UnityEngine;
using UnityEngine.UI;

public class NotificationPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text text;
    [SerializeField]
    private UnityEngine.UI.Text header;
    [SerializeField]
    public bool hideAll;

    public NotificationPopup() { }

    public void Initialize(string text, string header)
    {
        this.text.text = text;
        this.header.text = header;
    }
}
