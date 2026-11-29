using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
    public static class DOTweenModuleSprite
    {
        public static TweenerCore<Color, Color, ColorOptions> DOColor(this SpriteRenderer target, Color endValue, float duration) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOFade(this SpriteRenderer target, float endValue, float duration) { return default; }
        public static Sequence DOGradientColor(this SpriteRenderer target, Gradient gradient, float duration) { return default; }
        public static Tweener DOBlendableColor(this SpriteRenderer target, Color endValue, float duration) { return default; }
    }
}
