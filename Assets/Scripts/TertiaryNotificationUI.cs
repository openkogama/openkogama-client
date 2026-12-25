using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class TertiaryNotificationUI : MonoBehaviour
{
    private const float TARGET_FADEOUT_TIME = 0.15f;
    private const float TARGET_FADEIN_TIME = 0.1f;
    [SerializeField]
    private Image icon;
    private CanvasGroup canvasGroup;
    private Notification notification;
    private NotificationLifetime lifetime;

    public TertiaryNotificationUI() { }

    public void Initialize(Notification n, NotificationLifetime l, bool usesIcon)
    {
        notification = n;
        lifetime = l;
        if (icon != null)
        {
            icon.gameObject.SetActive(usesIcon);
        }
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        LayoutRebuilder.ForceRebuildLayoutImmediate(n.GetComponent<RectTransform>());
        StartCoroutine(NotificationAnimation());
    }

    private IEnumerator NotificationAnimation()
    {
        float fadeTime = 0f;
        while (fadeTime < TARGET_FADEIN_TIME)
        {
            fadeTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, MathFunctions.SmoothInverseLerp(0f, TARGET_FADEIN_TIME, fadeTime));
            yield return null;
        }
        yield return new WaitForSeconds((float)lifetime - TARGET_FADEOUT_TIME);
        fadeTime = 0f;
        while (fadeTime <= TARGET_FADEOUT_TIME)
        {
            fadeTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, MathFunctions.SmoothInverseLerp(0f, TARGET_FADEOUT_TIME, fadeTime));
            yield return null;
        }
        UnityEngine.Object.Destroy(notification.gameObject);
    }

    private void OnDisable()
    {
        if (notification != null)
        {
            UnityEngine.Object.Destroy(notification.gameObject);
        }
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
