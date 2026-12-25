using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(GridLayoutGroup))]
public class MainMenuGridAdjuster : MonoBehaviour
{
    [SerializeField]
    private float topOffset = 175f;
    [SerializeField]
    private float bottomOffsetWithoutGamePasses = 40f;
    [SerializeField]
    private float bottomOffsetWithGamePasses = 380f;
    private RectTransform rectTransform;
    private GridLayoutGroup grid;
    private int activeButtons;
    private float pollFrequency = 0.5f;

    public MainMenuGridAdjuster() { }

    private void Start()
    {
        grid = GetComponent<GridLayoutGroup>();
        rectTransform = transform as RectTransform;
        PhysicalBasedCanvasScaling.OnScreenDimentionsChanged = (Action)Delegate.Combine(PhysicalBasedCanvasScaling.OnScreenDimentionsChanged, new Action(SetGridSizeAndPosition));
        StartCoroutine(UpdateGridPeriodically());
    }

    private void OnDestroy()
    {
        PhysicalBasedCanvasScaling.OnScreenDimentionsChanged = (Action)Delegate.Remove(PhysicalBasedCanvasScaling.OnScreenDimentionsChanged, new Action(SetGridSizeAndPosition));
        StopAllCoroutines();
    }

    private IEnumerator UpdateGridPeriodically()
    {
        yield return null;
        while (true)
        {
            int activeButtonCount = GetActiveButtonCount();
            if (activeButtonCount != activeButtons)
            {
                activeButtons = activeButtonCount;
                SetGridSizeAndPosition();
            }
            yield return new WaitForSecondsRealtime(pollFrequency);
        }
    }

    private int GetActiveButtonCount()
    {
        int num = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
            {
                num++;
            }
        }
        return num;
    }

    private void SetGridSizeAndPosition()
    {
        float num = (GamePassesManager.GamePassesActive && GamePassProgressionController.IsProgressionEnabled) ? bottomOffsetWithGamePasses : bottomOffsetWithoutGamePasses;
        float num2 = (float)Screen.height / transform.lossyScale.y;
        float num3 = num2 - topOffset - num - (float)grid.padding.top - (float)grid.padding.bottom;
        Debug.Log(string.Format("Screen height: {0}\nheightBudget: {1}", num2, num3));
        int num4 = (activeButtons > 0) ? activeButtons : GetActiveButtonCount();
        int num5 = Mathf.FloorToInt(num3 / grid.cellSize.y);
        int num6 = Mathf.CeilToInt((float)num4 / (float)num5);
        int num7 = Mathf.CeilToInt((float)num4 / (float)num6);
        float x = (float)(num6 - 1) * grid.spacing.x + (float)num6 * grid.cellSize.x + (float)(grid.padding.left + grid.padding.right);
        float num8 = (float)(num7 - 1) * grid.spacing.y + (float)num7 * grid.cellSize.y + (float)(grid.padding.top + grid.padding.bottom);
        rectTransform.anchoredPosition = new Vector2(40f, 0f - (num3 * 0.5f + topOffset - num8 * 0.5f));
        rectTransform.sizeDelta = new Vector2(x, num8);
    }
}
