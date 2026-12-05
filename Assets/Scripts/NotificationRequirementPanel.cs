using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NotificationRequirementPanel : MonoBehaviour, INotificationRequirementPanel
{
    [SerializeField]
    protected Image checkmark;
    [SerializeField]
    public UnityEngine.UI.Text textField;

    public NotificationRequirementPanel() { }

    public virtual void OnToggleEnabled(object text, Sprite checkmarkSprite, bool enabled)
    {
        checkmark.sprite = checkmarkSprite;
        textField.text = text.ToString();
    }
}
