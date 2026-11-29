using System;
using System.Collections.Generic;

public class ReviveState
{
    private List<SafeSpotData> safePositions;
    private float minDistanceBetweenSafePositions;
    private int maxNumberOfSafePositions;
    private float safeSpotSuppressedTime;
    private float safeSpotSuppressedDuration;
    private int currentPreviewedSafePosition;

    public bool CanSafelySpawn { get => default; }
    public SafeSpotData SafeGroundedData { get => default; set { } }

    public ReviveState() { }

    public void ResetSafePostions() { }
    public void SuppressSafeSpotSaving(float duration) { }
    public void SetSafeGroundedDataIndex(int index) { }
    public SafeSpotData GetSafeGroundedDataAtSelectedIndex() { return default; }
    public List<SafeSpotData> GetSafeGroundedPositions() { return default; }
}
