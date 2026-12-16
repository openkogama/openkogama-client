using System;
using UnityEngine;

public class AudioBuild : MonoBehaviour
{
    [SerializeField]
    private StreamedAudioClipManual cubeAddedClipStream;
    [SerializeField]
    private StreamedAudioClipManual cubeRemovedClipStream;
    [SerializeField]
    private StreamedAudioClipManual faceMovedClipStream;
    [SerializeField]
    private StreamedAudioClipManual edgeMovedClipStream;
    [SerializeField]
    private StreamedAudioClipManual vertexMovedClipStream;
    [SerializeField]
    private StreamedAudioClipManual cubePaintedClipStream;
    [SerializeField]
    private StreamedAudioClipManual translateNotGridClipStream;
    [SerializeField]
    private StreamedAudioClipManual translateGridClipStream;
    private AudioSource buildSource = new AudioSource();
    private float currentTranslateMoveValue;

    public AudioBuild() { }

    private void Awake()
    {
        GameObject gameObject = new GameObject();
        gameObject.transform.parent = transform;
        buildSource = gameObject.AddComponent<AudioSource>();
        buildSource.playOnAwake = false;
        buildSource.spatialBlend = 0.86f;
        buildSource.minDistance = 20f;
        buildSource.maxDistance = 40f;
        buildSource.rolloffMode = AudioRolloffMode.Linear;
    }

    public void CubeAdded(Vector3 worldPos)
    {
        PlayClip(worldPos, cubeAddedClipStream.Clip, 0.8f, 1.1f);
    }

    public void CubeRemoved(Vector3 worldPos)
    {
        PlayClip(worldPos, cubeRemovedClipStream.Clip);
    }

    public void FaceMoved(Vector3 worldPos)
    {
        PlayClip(worldPos, faceMovedClipStream.Clip, 0.5f, 1.4f);
    }

    public void EdgeMoved(Vector3 worldPos)
    {
        PlayClip(worldPos, edgeMovedClipStream.Clip);
    }

    public void VertexMoved(Vector3 worldPos)
    {
        PlayClip(worldPos, vertexMovedClipStream.Clip);
    }

    public void CubePainted(Vector3 worldPos)
    {
        PlayClip(worldPos, cubePaintedClipStream.Clip);
    }

    public void Translate(float moveValue, bool moveToGridPos, Vector3 worldPos) { }
    private void PlayClip(Vector3 worldPos, AudioClip audioClip, float pitchMin = 1f, float pitchMax = 1f, float volumeMin = 0.7f, float volumeMax = 1f, bool checkSourceTime = true) { }
}
