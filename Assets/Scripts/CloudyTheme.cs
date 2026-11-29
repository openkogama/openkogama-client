using System;
using UnityEngine;

public class CloudyTheme : CloudyThemeBase
{
    [Header("Meta")]
    [SerializeField]
    private string identifier;
    [SerializeField]
    private string displayName;
    [SerializeField]
    private string description;

    public override string Identifier { get => default; }
    public override string DisplayName { get => default; }
    public override string Description { get => default; }

    public CloudyTheme() { }

    private string Validate(string str) { return default; }
}
