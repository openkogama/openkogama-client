using System;
using System.Collections.Generic;
using Borodar.FarlandSkies.CloudyCrownPro.DotParams;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public static class ServerContent
{
    private const string ThemeFolder = "Themes/";
    private const float WaitLimit = 10f;

    private static UnityWebRequest request;
    private static float startedAt;
    private static JArray sounds;
    private static JArray themes;
    private static GameObject holder;

    public static bool Pending => request != null && Time.realtimeSinceStartup - startedAt < WaitLimit;

    public static void Load(string sessionUrl)
    {
        int session = sessionUrl.IndexOf("/session", StringComparison.Ordinal);
        if (session < 0 || !sessionUrl.StartsWith("http", StringComparison.Ordinal) || request != null)
        {
            return;
        }
        startedAt = Time.realtimeSinceStartup;
        request = UnityWebRequest.Get(sessionUrl.Substring(0, session) + "/api/content?client=3.5.25");
        request.SendWebRequest().completed += _ => Finish();
    }

    private static void Finish()
    {
        try
        {
            if (request.result == UnityWebRequest.Result.Success)
            {
                JObject content = JObject.Parse(request.downloadHandler.text);
                sounds = content["sounds"] as JArray;
                themes = content["themes"] as JArray;
                ApplyThemes();
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            request.Dispose();
            request = null;
        }
    }

    public static List<StreamedAudioClipInfo> WithSounds(List<StreamedAudioClipInfo> known)
    {
        if (sounds == null || sounds.Count == 0 || known.Count == 0)
        {
            return known;
        }
        HashSet<string> categories = new HashSet<string>();
        HashSet<string> urls = new HashSet<string>();
        foreach (StreamedAudioClipInfo info in known)
        {
            categories.Add(info.category);
            urls.Add(info.url);
        }
        List<StreamedAudioClipInfo> all = new List<StreamedAudioClipInfo>(known);
        foreach (JToken sound in sounds)
        {
            if (!urls.Add((string)sound["url"]))
            {
                continue;
            }
            string group = (string)sound["group"];
            all.Add(new StreamedAudioClipInfo
            {
                url = (string)sound["url"],
                name = (string)sound["name"],
                category = categories.Contains(group) ? group : known[0].category
            });
        }
        return all;
    }

    private static void ApplyThemes()
    {
        ThemeRepository repository = ThemeRepository.Instance;
        if (themes == null || repository == null)
        {
            return;
        }
        foreach (JToken spec in themes)
        {
            string name = (string)spec["name"];
            string basis = (string)spec["base"] ?? name;
            if (!repository.Has(basis) || !(spec["files"] is JObject files))
            {
                continue;
            }
            Dictionary<string, string> urls = new Dictionary<string, string>();
            JObject textures = spec["textures"] as JObject;
            if (textures != null)
            {
                foreach (JProperty texture in textures.Properties())
                {
                    if (files[texture.Name] != null)
                    {
                        urls[ThemeFolder + (string)spec["folder"] + "/" + (string)files[texture.Name]] = (string)texture.Value;
                    }
                }
            }
            Theme theme = repository.GetThemePrefab(basis);
            if (name != basis)
            {
                if (repository.Has(name) || !(theme is CloudyTheme))
                {
                    continue;
                }
                theme = Copy(theme);
                RectTransform button = theme.ThemeButtonImagePrefab;
                if (textures != null && textures["preview"] != null && button != null)
                {
                    theme.ThemeButtonImagePrefab = Copy(button);
                }
                ((CloudyTheme)theme).Customize(name, (string)spec["title"] ?? name, (string)spec["description"] ?? string.Empty, spec["settings"] as JObject);
                repository.Add(theme);
            }
            Retarget(theme, urls);
            if (theme.ThemeButtonImagePrefab != null)
            {
                Retarget(theme.ThemeButtonImagePrefab, urls);
            }
            if (spec["cycle"] is JObject cycle)
            {
                foreach (DayNightCycle dayNightCycle in theme.GetComponentsInChildren<DayNightCycle>(includeInactive: true))
                {
                    dayNightCycle.Customize(cycle, name);
                }
            }
        }
    }

    private static T Copy<T>(T prefab) where T : Component
    {
        if (holder == null)
        {
            holder = new GameObject("ServerContent");
            holder.SetActive(false);
            UnityEngine.Object.DontDestroyOnLoad(holder);
        }
        T copy = UnityEngine.Object.Instantiate(prefab, holder.transform, worldPositionStays: false);
        copy.name = prefab.name;
        return copy;
    }

    private static void Retarget(Component root, Dictionary<string, string> urls)
    {
        foreach (StreamingAsset asset in root.GetComponentsInChildren<StreamingAsset>(includeInactive: true))
        {
            if (asset.Url != null && urls.TryGetValue(asset.Url, out string url))
            {
                asset.Url = url;
            }
        }
    }

    public static Color ToColor(JToken value)
    {
        if (value is JObject channels)
        {
            return new Color((float)channels["Red"], (float)channels["Green"], (float)channels["Blue"], (float)channels["Alpha"]);
        }
        JArray list = (JArray)value;
        return new Color((float)list[0], (float)list[1], (float)list[2], list.Count > 3 ? (float)list[3] : 1f);
    }

    public static void Fill(DayNightCycleColorPresets.Preset preset, JObject cycle)
    {
        Fill(preset.Sky, cycle["sky"], key => new SkyParam { TopColor = ToColor(key["top"]), BottomColor = ToColor(key["bottom"]) });
        Fill(preset.Sun, cycle["sun"], Celestial);
        Fill(preset.Moon, cycle["moon"], Celestial);
        Fill(preset.Stars, cycle["stars"], key => new StarsParam { TintColor = ToColor(key["tint"]) });
    }

    private static CelestialParam Celestial(JToken key)
    {
        return new CelestialParam { TintColor = ToColor(key["tint"]), LightColor = ToColor(key["light"]), LightIntencity = (float)key["intensity"] };
    }

    private static void Fill<T>(SortedParamsList<T> list, JToken keys, Func<JToken, T> read) where T : DotParam
    {
        if (!(keys is JArray array) || array.Count == 0)
        {
            return;
        }
        T[] values = new T[array.Count];
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = read(array[i]);
            values[i].Time = (float)array[i]["time"];
        }
        list.Params = values;
    }
}
