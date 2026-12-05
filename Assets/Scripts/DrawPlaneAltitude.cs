using System;
using UnityEngine;
using UnityEngine.UI;

public class DrawPlaneAltitude : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text altitudeText;

    public DrawPlaneAltitude() { }

    private void Update()
    {
        if (altitudeText.text != DrawPlane.Altitude.ToString())
        {
            altitudeText.text = DrawPlane.Altitude.ToString();
        }
    }
}
