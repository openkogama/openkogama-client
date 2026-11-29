using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class LocationIndicatorsManager : MonoBehaviour
{
    private const float UpdateIntervalSeconds = 0.5f;
    [SerializeField]
    private LocationIndicator indicatorPrefab;
    private Dictionary<int, LocationIndicator> indicators;
    private IEnumerator updateCoroutine;

    public static LocationIndicatorsManager Instance { get; private set; }

    public LocationIndicatorsManager() { }

    private void Awake() { }
    private void Start() { }
    private void JSON_Unstripper() { }
    private void ReceivedPlanetPermissionsDataCallback(Dictionary<int, List<int>> data) { }
    private void SetIndicatorsPermissions() { }
    private IEnumerator UpdateCoroutine() { return default; }
    private void CreateOrDestroyIndicators() { }
    private bool CreateIndicatorIfNotDefined(MVPlayer player) { return default; }
    private void OnDestroy() { }
}
