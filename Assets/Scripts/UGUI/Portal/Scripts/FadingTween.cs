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

        public void FadeIn(float duration) { }
        public void FadeOut(float duration) { }
        private void Fade(float endValue, float duration, TweenCallback onEnd) { }
        private IEnumerator TestFade() { return default; }
    }
}
