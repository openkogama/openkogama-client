using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class ThemeSpawner : MonoBehaviour
{
    public ThemeSpawner() { }

    protected void Start()
    {
        Theme theme = Object.Instantiate(ThemeRepository.Instance.GetThemePrefab("Animals"));
        theme.InitializeForPreview();
        theme.Activate();
    }
}
