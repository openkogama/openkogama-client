using UnityEngine.UI;
using System;
using UnityEngine;

[ExecuteInEditMode]
public class SafeAreaPadding : MonoBehaviour
{
    [SerializeField]
    private float cutoutAreaThreshold = 5000f;
    [SerializeField]
    private RectTransform canvasRect;

    private struct MinMaxArea
    {
        public Vector2 min;
        public Vector2 max;
        public float area;
    }

    public SafeAreaPadding() { }

    private void Start()
    {
        float num = 0f;
        Rect[] cutouts = Screen.cutouts;
        foreach (Rect rect in cutouts)
        {
            num += rect.width * rect.height;
        }
        if (num > cutoutAreaThreshold)
        {
            RectTransform component = GetComponent<RectTransform>();
            float num2 = canvasRect.rect.width / (float)Screen.width;
            float num3 = canvasRect.rect.height / (float)Screen.height;
            ValueTuple<Vector2, Vector2> valueTuple = CalculateMinMaxSafeAreas();
            Vector2 item = valueTuple.Item1;
            Vector2 item2 = valueTuple.Item2;
            Vector2 offsetMax = new Vector2((item2.x - (float)Screen.width) * num2, item.y * num3);
            Vector2 offsetMin = new Vector2(item.x * num2, (item2.y - (float)Screen.height) * num3);
            component.offsetMax = offsetMax;
            component.offsetMin = offsetMin;
            CanvasScaler component2 = canvasRect.GetComponent<CanvasScaler>();
            component2.referenceResolution = new Vector2(component2.referenceResolution.x, Mathf.Abs(offsetMax.y) + component2.referenceResolution.y + Mathf.Abs(offsetMin.y));
        }
    }

    private ValueTuple<Vector2, Vector2> CalculateMinMaxSafeAreas()
    {
        Vector2 min = new Vector2(0f, 0f);
        Vector2 max = new Vector2(Screen.width, Screen.height);
        Rect[] cutouts = Screen.cutouts;
        foreach (Rect rect in cutouts)
        {
            MinMaxArea bestSetup = default(MinMaxArea);
            bestSetup = CalculateMinMaxWithLargestArea(new Vector2(Mathf.Max(min.x, rect.xMax), min.y), max, bestSetup);
            bestSetup = CalculateMinMaxWithLargestArea(min, new Vector2(Mathf.Min(max.x, rect.xMin), max.y), bestSetup);
            bestSetup = CalculateMinMaxWithLargestArea(new Vector2(min.x, Mathf.Max(min.y, rect.yMax)), max, bestSetup);
            bestSetup = CalculateMinMaxWithLargestArea(min, new Vector2(max.x, Mathf.Min(max.y, rect.yMin)), bestSetup);
            min = bestSetup.min;
            max = bestSetup.max;
        }
        return new ValueTuple<Vector2, Vector2>(min, max);
    }

    private MinMaxArea CalculateMinMaxWithLargestArea(Vector2 min, Vector2 max, MinMaxArea bestSetup)
    {
        float num = Mathf.Abs(max.y - min.y) * Mathf.Abs(max.x - min.x);
        if (num > bestSetup.area)
        {
            MinMaxArea result = default(MinMaxArea);
            result.min = min;
            result.max = max;
            result.area = num;
            return result;
        }
        return bestSetup;
    }
}
