using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using ThemeAttributes;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract class CloudyThemeBase : Theme
{
    [Header("Attributes", order = 1)]
    [Header("Day/night-cycle", order = 2)]
    [SerializeField]
    private BoolAttribute useDayNightCycle;
    [SerializeField]
    private BoolAttribute useServerTime;
    [SerializeField]
    private IntAttribute colorPreset;
    [SerializeField]
    private FloatAttribute gameStartTime;
    [SerializeField]
    private FloatAttribute cycleLength;
    [SerializeField]
    private FloatAttribute sunAltitude;
    [SerializeField]
    private FloatAttribute sunLongitude;
    [SerializeField]
    private FloatAttribute moonAltitude;
    [SerializeField]
    private FloatAttribute moonLongitude;
    [Header("Sky")]
    [SerializeField]
    private ColorAttribute topColor;
    [SerializeField]
    private ColorAttribute bottomColor;
    [Header("Stars")]
    [SerializeField]
    private ColorAttribute starsTint;
    [SerializeField]
    private FloatAttribute starsExtinction;
    [SerializeField]
    private FloatAttribute starsTwinkilingSpeed;
    [Header("Sun")]
    [SerializeField]
    private ColorAttribute sunTint;
    [SerializeField]
    private FloatAttribute sunSize;
    [SerializeField]
    private FloatAttribute sunHeight;
    [SerializeField]
    private FloatAttribute sunAxis;
    [SerializeField]
    private FloatAttribute sunLightContrast;
    [SerializeField]
    private FloatAttribute sunLightIntensity;
    [SerializeField]
    private FloatAttribute sunFlareBrightness;
    [Header("Moon")]
    [SerializeField]
    private ColorAttribute moonTint;
    [SerializeField]
    private FloatAttribute moonSize;
    [SerializeField]
    private FloatAttribute moonHeight;
    [SerializeField]
    private FloatAttribute moonAxis;
    [SerializeField]
    private FloatAttribute moonLightContrast;
    [SerializeField]
    private FloatAttribute moonLightIntensity;
    [SerializeField]
    private FloatAttribute moonFlareBrightness;
    [Header("Clouds")]
    [SerializeField]
    private FloatAttribute cloudsHeight;
    [SerializeField]
    private FloatAttribute cloudsOffset;
    [SerializeField]
    private FloatAttribute cloudsRotationSpeed;
    [Header("Fog")]
    [SerializeField]
    private BoolAttribute useFog;
    [SerializeField]
    private FloatAttribute fogDensity;
    [Header("Misc")]
    [SerializeField]
    private FloatAttribute exposure;
    [Header("Dependencies")]
    [SerializeField]
    private ThemeSkybox skybox;
    [SerializeField]
    private DayNightCycle dayNightCycle;
    [SerializeField]
    private DayNightCycleController cycleControllerPrefab;

    public override List<RectTransform> Controllers
    {
        get
        {
            List<RectTransform> list = new List<RectTransform>(0);
            if (useDayNightCycle.Value && !useServerTime.Value)
            {
                DayNightCycleController dayNightCycleController = Object.Instantiate(cycleControllerPrefab);
                dayNightCycleController.Initialize(dayNightCycle);
                list.Add((RectTransform)dayNightCycleController.transform);
            }
            return list;
        }
    }

    public ThemeSkybox Skybox
    {
        get
        {
            return skybox;
        }
        private set
        {
            skybox = value;
        }
    }

    public static class SettingGroups
    {
        public const int all = 0;
        public const int dayNightCycleOn = 1;
        public const int dayNightCycleOff = 2;
        public const int realTimeOn = 4;
        public const int realTimeOff = 8;
        public const int fogEnabled = 16;
        public const int fogDisabled = 32;
    }

    protected CloudyThemeBase() { }

    public override void ThemeReset()
    {
        base.ThemeReset();
        dayNightCycle.Reset();
    }

    protected void SetDefaults(JObject settings)
    {
        foreach (JProperty setting in settings.Properties())
        {
            JToken value = setting.Value;
            switch (setting.Name)
            {
                case "useDayNightCycle":
                    useDayNightCycle.SetDefault((bool)value);
                    break;
                case "useServerTime":
                    useServerTime.SetDefault((bool)value);
                    break;
                case "colorPresetIndex":
                    colorPreset.SetDefault((int)value);
                    break;
                case "gameStartTime":
                    gameStartTime.SetDefault((float)value);
                    break;
                case "cycleLength":
                    cycleLength.SetDefault((float)value);
                    break;
                case "sunAltitude":
                    sunAltitude.SetDefault((float)value);
                    break;
                case "sunLongitude":
                    sunLongitude.SetDefault((float)value);
                    break;
                case "moonAltitude":
                    moonAltitude.SetDefault((float)value);
                    break;
                case "moonLongitude":
                    moonLongitude.SetDefault((float)value);
                    break;
                case "topColor":
                    topColor.SetDefault(ServerContent.ToColor(value));
                    break;
                case "bottomColor":
                    bottomColor.SetDefault(ServerContent.ToColor(value));
                    break;
                case "starsTint":
                    starsTint.SetDefault(ServerContent.ToColor(value));
                    break;
                case "starsExtinction":
                    starsExtinction.SetDefault((float)value);
                    break;
                case "starsTwinklingSpeed":
                    starsTwinkilingSpeed.SetDefault((float)value);
                    break;
                case "sunTint":
                    sunTint.SetDefault(ServerContent.ToColor(value));
                    break;
                case "sunSize":
                    sunSize.SetDefault((float)value);
                    break;
                case "sunHeight":
                    sunHeight.SetDefault((float)value);
                    break;
                case "sunAxis":
                    sunAxis.SetDefault((float)value);
                    break;
                case "sunLightContrast":
                    sunLightContrast.SetDefault((float)value);
                    break;
                case "sunLightIntensity":
                    sunLightIntensity.SetDefault((float)value);
                    break;
                case "sunFlareBrightness":
                    sunFlareBrightness.SetDefault((float)value);
                    break;
                case "moonTint":
                    moonTint.SetDefault(ServerContent.ToColor(value));
                    break;
                case "moonSize":
                    moonSize.SetDefault((float)value);
                    break;
                case "moonHeight":
                    moonHeight.SetDefault((float)value);
                    break;
                case "moonAxis":
                    moonAxis.SetDefault((float)value);
                    break;
                case "moonLightContrast":
                    moonLightContrast.SetDefault((float)value);
                    break;
                case "moonLightIntensity":
                    moonLightIntensity.SetDefault((float)value);
                    break;
                case "moonFlareBrightness":
                    moonFlareBrightness.SetDefault((float)value);
                    break;
                case "cloudsHeight":
                    cloudsHeight.SetDefault((float)value);
                    break;
                case "cloudsOffset":
                    cloudsOffset.SetDefault((float)value);
                    break;
                case "cloudsRotationSpeed":
                    cloudsRotationSpeed.SetDefault((float)value);
                    break;
                case "useFog":
                    useFog.SetDefault((bool)value);
                    break;
                case "fogDensity":
                    fogDensity.SetDefault((float)value);
                    break;
                case "exposure":
                    exposure.SetDefault((float)value);
                    break;
            }
        }
    }

    protected override void InitializeAttributes()
    {
        useDayNightCycle.Initialize(Settings, "useDayNightCycle", 0, ToggleDayNightCycle);
        useServerTime.Initialize(Settings, "useServerTime", 1, ToggleDayNightCycleUseServerTime);
        colorPreset.Initialize(Settings, "colorPresetIndex", 1, (int i) =>
        {
            dayNightCycle.ColorPreset = i;
        });
        gameStartTime.Initialize(Settings, "gameStartTime", 9, (float f) =>
        {
            dayNightCycle.InitialTimeOfDay = f;
        });
        cycleLength.Initialize(Settings, "cycleLength", 9, (float f) =>
        {
            dayNightCycle.CycleLength = f;
        });
        topColor.Initialize(Settings, "topColor", 2, (Color c) =>
        {
            skybox.TopColor = c;
        });
        bottomColor.Initialize(Settings, "bottomColor", 2, (Color c) =>
        {
            skybox.BottomColor = c;
        });
        starsTint.Initialize(Settings, "starsTint", 2, (Color c) =>
        {
            skybox.StarsTint = c;
        });
        starsExtinction.Initialize(Settings, "starsExtinction", 0, (float f) =>
        {
            skybox.StarsExtinction = f;
        });
        starsTwinkilingSpeed.Initialize(Settings, "starsTwinklingSpeed", 0, (float f) =>
        {
            skybox.StarsTwinklingSpeed = f;
        });
        sunTint.Initialize(Settings, "sunTint", 2, (Color c) =>
        {
            skybox.SunTint = c;
            skybox.RecalculateSunLight();
        });
        sunSize.Initialize(Settings, "sunSize", 0, (float f) =>
        {
            skybox.SunSize = f;
        });
        sunHeight.Initialize(Settings, "sunHeight", 2, (float f) =>
        {
            skybox.SunHeight = f;
            skybox.RecalculateSunLight();
        });
        sunAxis.Initialize(Settings, "sunAxis", 2, (float f) =>
        {
            skybox.SunAxisDegrees = f;
        });
        sunAltitude.Initialize(Settings, "sunAltitude", 1, (float f) =>
        {
            dayNightCycle.SunAltitude = f;
        });
        sunLongitude.Initialize(Settings, "sunLongitude", 1, (float f) =>
        {
            dayNightCycle.SunLongitude = f;
        });
        sunLightContrast.Initialize(Settings, "sunLightContrast", 2, (float f) =>
        {
            skybox.SunLightContrast = f;
            skybox.RecalculateSunLight();
        });
        sunLightIntensity.Initialize(Settings, "sunLightIntensity", 2, (float f) =>
        {
            skybox.SunLightIntensity = f;
            skybox.RecalculateSunLight();
        });
        sunFlareBrightness.Initialize(Settings, "sunFlareBrightness", 0, (float f) =>
        {
            skybox.SunFlareBrightness = f;
        });
        moonTint.Initialize(Settings, "moonTint", 2, (Color c) =>
        {
            skybox.MoonTint = c;
            skybox.RecalculateMoonLight();
        });
        moonSize.Initialize(Settings, "moonSize", 0, (float f) =>
        {
            skybox.MoonSize = f;
        });
        moonHeight.Initialize(Settings, "moonHeight", 2, (float f) =>
        {
            skybox.MoonHeight = f;
            skybox.RecalculateMoonLight();
        });
        moonAxis.Initialize(Settings, "moonAxis", 2, (float f) =>
        {
            skybox.MoonAxisDegrees = f;
        });
        moonAltitude.Initialize(Settings, "moonAltitude", 1, (float f) =>
        {
            dayNightCycle.MoonAltitude = f;
        });
        moonLongitude.Initialize(Settings, "moonLongitude", 1, (float f) =>
        {
            dayNightCycle.MoonLongitude = f;
        });
        moonLightContrast.Initialize(Settings, "moonLightContrast", 2, (float f) =>
        {
            skybox.MoonLightContrast = f;
            skybox.RecalculateMoonLight();
        });
        moonLightIntensity.Initialize(Settings, "moonLightIntensity", 2, (float f) =>
        {
            skybox.MoonLightIntensity = f;
            skybox.RecalculateMoonLight();
        });
        moonFlareBrightness.Initialize(Settings, "moonFlareBrightness", 0, (float f) =>
        {
            skybox.MoonFlareBrightness = f;
        });
        cloudsHeight.Initialize(Settings, "cloudsHeight", 0, (float f) =>
        {
            skybox.CloudsHeight = f;
        });
        cloudsOffset.Initialize(Settings, "cloudsOffset", 0, (float f) =>
        {
            skybox.CloudsOffset = f;
        });
        cloudsRotationSpeed.Initialize(Settings, "cloudsRotationSpeed", 0, (float f) =>
        {
            skybox.CloudsRotationSpeed = f;
        });
        useFog.Initialize(Settings, "useFog", 0, ToggleFog);
        fogDensity.Initialize(Settings, "fogDensity", 16, (float f) =>
        {
            skybox.FogDensity = f;
        });
        exposure.Initialize(Settings, "exposure", 0, (float f) =>
        {
            skybox.Exposure = f;
        });
    }

    protected override void InitializeComponents()
    {
        skybox.Initialize(this);
        dayNightCycle.Initialize();
    }

    private void ToggleDayNightCycle(bool b)
    {
        dayNightCycle.enabled = b;
        if (b)
        {
            Settings.DisableAttributeGroups(2);
            Settings.EnableAttributeGroups(1);
        }
        else
        {
            Settings.DisableAttributeGroups(1);
            Settings.EnableAttributeGroups(2);
        }
    }

    private void ToggleDayNightCycleUseServerTime(bool b)
    {
        dayNightCycle.UseServerTime = b;
        if (b)
        {
            Settings.DisableAttributeGroups(8);
            Settings.EnableAttributeGroups(4);
        }
        else
        {
            Settings.DisableAttributeGroups(4);
            Settings.EnableAttributeGroups(8);
        }
    }

    private void ToggleFog(bool b)
    {
        skybox.FogEnabled = b;
        if (b)
        {
            Settings.DisableAttributeGroups(32);
            Settings.EnableAttributeGroups(16);
        }
        else
        {
            Settings.DisableAttributeGroups(16);
            Settings.EnableAttributeGroups(32);
        }
    }
}
