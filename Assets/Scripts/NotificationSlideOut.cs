using System;
using UnityEngine;

public class NotificationSlideOut : MonoBehaviour
{
    [SerializeField]
    private Notification notification;
    [SerializeField]
    private Vector2 slideVelocity;
    [Range(0f, 1f)]
    [SerializeField]
    private float slideOutStartTime;

    public NotificationSlideOut() { }

    private void OnValidate() { }
    protected void Update() { }
}
