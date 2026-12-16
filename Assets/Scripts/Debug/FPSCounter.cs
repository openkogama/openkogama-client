using System;
using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
    [SerializeField]
    private Text fpsText;
    private float frameUpdateRate = 0.5f;
    private float currTime;

    private void Update()
    {
        currTime += Time.deltaTime;
        if (currTime > frameUpdateRate)
        {
            fpsText.text = FpsCounter.Fps.ToString("F0");
            currTime = 0f;
        }
    }
}
