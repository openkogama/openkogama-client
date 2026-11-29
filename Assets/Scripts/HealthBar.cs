using System;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public Transform healthPivot;
    public Transform oxygenPivot;

    public float MaxHealth { get; set; }
    public float Health { get => default; set { } }
    public float Oxygen { set { } }

    public HealthBar() { }

    private void SetScaleFromHealth(float value) { }
}
