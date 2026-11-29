using System;
using System.Collections.Generic;
using UnityEngine;

public static class StaticBatchingUtilityWrapper
{
    public const bool enableStaticBatching = false;
    private static List<GameObject> staticGameObjects;

    static StaticBatchingUtilityWrapper() { }

    public static void Add(GameObject go) { }
    public static void Combine() { }
}
