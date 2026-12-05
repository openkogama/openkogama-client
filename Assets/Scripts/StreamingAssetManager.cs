using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class StreamingAssetManager : MonoBehaviour
{
    public StreamingAssetManager() { }

    public void Instantiate(StreamingAsset streamingAssetPrefab)
    {
        StreamingAsset streamingAsset = Object.Instantiate(streamingAssetPrefab);
        streamingAsset.transform.SetParent(MVGameControllerBase.StreamingAssetManager.transform, worldPositionStays: false);
    }
}
