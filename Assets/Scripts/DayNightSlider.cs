using System;
using UnityEngine.UI;

public class DayNightSlider : Slider
{
    public DayNightSlider() { }

    public void SetValue(float val, bool sendEvent)
    {
        Set(val, sendEvent);
    }
}
