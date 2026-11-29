using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public static class AudioEventHandler
{
    private static AudioBuild audioBuild;
    private static List<TranslateSoundData> translateSoundDatas;

    static AudioEventHandler() { }

    public static void PlaySound(AudioActions audioAction, IntVector localPos, GameObject gameObject) { }
    public static void Init(AudioBuild audioBuild) { }
    public static void Destroy() { }
    public static void AddTranslateSoundData(float moveValue, bool moveToGridPos, Vector3 worldPos) { }
    public static void Update() { }
    private static void HandleTranslateData() { }
}
