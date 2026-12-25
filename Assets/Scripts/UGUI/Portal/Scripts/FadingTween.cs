using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace UGUI.Portal.Scripts
{
    [RequireComponent(typeof(CanvasGroup))]
    public class FadingTween : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup canvasGroup;
        private Tween fadeTween;

        public FadingTween() { }

        public void FadeIn(float duration)
        {
            Fade(1f, duration, () =>
            {
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            });
        }

        public void FadeOut(float duration)
        {
            Fade(0f, duration, () =>
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            });
        }

        private void Fade(float endValue, float duration, TweenCallback onEnd)
        {
            if (fadeTween != null)
            {
                fadeTween.Kill();
            }
            fadeTween = canvasGroup.DOFade(endValue, duration);
            fadeTween.onComplete += onEnd;
        }

        private IEnumerator TestFade()
        {
            yield return new WaitForSeconds(2f);
            FadeOut(1f);
            yield return new WaitForSeconds(3f);
            FadeIn(1f);
        }
    }
}
