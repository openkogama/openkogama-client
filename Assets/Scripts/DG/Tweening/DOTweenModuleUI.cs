using System;
using System.Globalization;
using DG.Tweening.Core;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
    public static class DOTweenModuleUI
    {
        public static class Utils
        {
            public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to) { return default; }
        }

        public static TweenerCore<float, float, FloatOptions> DOFade(this CanvasGroup target, float endValue, float duration) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOColor(this Graphic target, Color endValue, float duration) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOFade(this Graphic target, float endValue, float duration) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOColor(this Image target, Color endValue, float duration) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOFade(this Image target, float endValue, float duration) { return default; }
        public static TweenerCore<float, float, FloatOptions> DOFillAmount(this Image target, float endValue, float duration) { return default; }
        public static Sequence DOGradientColor(this Image target, Gradient gradient, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOFlexibleSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOMinSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOPreferredSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOColor(this Outline target, Color endValue, float duration) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOFade(this Outline target, float endValue, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOScale(this Outline target, Vector2 endValue, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPos(this RectTransform target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosX(this RectTransform target, float endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosY(this RectTransform target, float endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3D(this RectTransform target, Vector3 endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DX(this RectTransform target, float endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DY(this RectTransform target, float endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DZ(this RectTransform target, float endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMax(this RectTransform target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMin(this RectTransform target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivot(this RectTransform target, Vector2 endValue, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotX(this RectTransform target, float endValue, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotY(this RectTransform target, float endValue, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, VectorOptions> DOSizeDelta(this RectTransform target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static Tweener DOPunchAnchorPos(this RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false) { return default; }
        public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full) { return default; }
        public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full) { return default; }
        public static Sequence DOJumpAnchorPos(this RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false) { return default; }
        public static Tweener DONormalizedPos(this ScrollRect target, Vector2 endValue, float duration, bool snapping = false) { return default; }
        public static Tweener DOHorizontalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false) { return default; }
        public static Tweener DOVerticalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<float, float, FloatOptions> DOValue(this Slider target, float endValue, float duration, bool snapping = false) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOColor(this UnityEngine.UI.Text target, Color endValue, float duration) { return default; }
        public static TweenerCore<int, int, NoOptions> DOCounter(this UnityEngine.UI.Text target, int fromValue, int endValue, float duration, bool addThousandsSeparator = true, CultureInfo culture = null) { return default; }
        public static TweenerCore<Color, Color, ColorOptions> DOFade(this UnityEngine.UI.Text target, float endValue, float duration) { return default; }
        public static TweenerCore<string, string, StringOptions> DOText(this UnityEngine.UI.Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null) { return default; }
        public static Tweener DOBlendableColor(this Graphic target, Color endValue, float duration) { return default; }
        public static Tweener DOBlendableColor(this Image target, Color endValue, float duration) { return default; }
        public static Tweener DOBlendableColor(this UnityEngine.UI.Text target, Color endValue, float duration) { return default; }
        public static TweenerCore<Vector2, Vector2, CircleOptions> DOShapeCircle(this RectTransform target, Vector2 center, float endValueDegrees, float duration, bool relativeCenter = false, bool snapping = false) { return default; }
    }
}
