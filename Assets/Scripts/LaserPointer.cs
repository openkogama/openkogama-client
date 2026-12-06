using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserPointer : MonoBehaviour, ILaserPointer
{
    private const float syncInverval = 0.4f;
    public Vector3 offset = new Vector3(0.43f, -0.36f, 0.5f);
    [SerializeField]
    private Transform cube;
    [SerializeField]
    private LineRenderer lineRenderer;
    [SerializeField]
    private Material insertingMaterial;
    [SerializeField]
    private Material deleteMaterial;
    [SerializeField]
    private Material transformingMaterial;
    public Color beamObjectColor = new Color(0f, 1f, 0f, 0.8f);
    public Color beamDeleteColor = new Color(1f, 0f, 0f, 0.8f);
    public Color beamEditColor = new Color(0f, 0f, 1f, 0.8f);
    [SerializeField]
    private Renderer cubeRenderer;
    [SerializeField]
    private MeshFilter cubeMeshFilter;
    private Material currentCubeMaterial;
    private byte currentCubeMaterialId;
    private Color beamColor = new Color(1f, 0f, 0f, 0.8f);
    private LaserPointerState state;
    private Vector3 relativeTargetPosition = default;
    private bool isFiring;
    private float activeDuration;
    private float currentLaserAlpha;
    private float lastSyncTime;
    private Dictionary<object, object> syncBuffer = new Dictionary<object, object>();
    public Action<bool, bool> OnLaserActive;
    private bool isActive;
    private bool isLocal;
    private MVRuntimeDataVariable currentItem;

    public Renderer CubeRenderer => cubeRenderer;
    public MeshFilter CubeMeshFilter => cubeMeshFilter;

    public LaserPointer() { }

    public void SetLaserActiveState(bool isActive)
    {
        this.isActive = isActive;
    }

    public void Initialize(bool isLocal, MVRuntimeDataVariable currentItem, Transform parent)
    {
        this.isLocal = isLocal;
        this.currentItem = currentItem;
        transform.parent = parent;
        if (!isLocal)
        {
            currentItem.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(currentItem.OnChange, new MVRuntimeDataVariable.OnChangeDelegate(OnChange));
        }
    }

    private void OnChange(object newvalue)
    {
        OnStateChanged((Dictionary<object, object>)newvalue);
    }

    public void SetCurrentCubeMaterial(byte cubeMaterial)
    {
        currentCubeMaterialId = cubeMaterial;
        SyncState(new Dictionary<object, object> { { "cm", currentCubeMaterialId } });
        ApplyMaterialForState();
    }

    public void SetLaserCubeVisible(bool visible)
    {
        CubeRenderer.enabled = visible;
    }

    public void ChangeState(LaserPointerState newState)
    {
        state = newState;
        ApplyMaterialForState();
        SyncState(new Dictionary<object, object> { 
        {
            "st",
            (byte)state
        } });
    }

    public void UpdatePosition(Vector3 to)
    {
        relativeTargetPosition = to - cube.position;
        IntervalSyncState(new Dictionary<object, object>
        {
            { "tx", relativeTargetPosition.x },
            { "ty", relativeTargetPosition.y },
            { "tz", relativeTargetPosition.z }
        }, 0.4f);
    }

    public void ActivateLaserForDuration(float duration)
    {
        isActive = true;
        activeDuration = Mathf.Min(activeDuration + duration, 0.2f);
        StopCoroutine("DoDeactivateLaserAfterDuration");
        StartCoroutine("DoDeactivateLaserAfterDuration");
    }

    public void OnStateChanged(Dictionary<object, object> newState)
    {
        if (!isLocal)
        {
            if (newState.ContainsKey("tx"))
            {
                relativeTargetPosition.x = (float)newState["tx"];
            }
            if (newState.ContainsKey("ty"))
            {
                relativeTargetPosition.y = (float)newState["ty"];
            }
            if (newState.ContainsKey("tz"))
            {
                relativeTargetPosition.z = (float)newState["tz"];
            }
            if (newState.ContainsKey("st"))
            {
                state = (LaserPointerState)(byte)newState["st"];
                ApplyMaterialForState();
            }
            if (newState.ContainsKey("fire"))
            {
                isActive = (bool)newState["fire"];
            }
            if (newState.ContainsKey("cm"))
            {
                currentCubeMaterialId = (byte)newState["cm"];
                ApplyMaterialForState();
            }
        }
    }

    public void OnEquip()
    {
        if (isLocal)
        {
            cube.parent = Camera.main.transform;
            cube.localPosition = offset;
        }
        enabled = true;
        gameObject.SetActive(value: true);
        cube.gameObject.SetActive(value: true);
    }

    public void SubscribeToCommands()
    {
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.OnCubeMaterialChanged += SetCurrentCubeMaterial;
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.OnActivateLaserForDuration += ActivateLaserForDuration;
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.OnChangeState += ChangeState;
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.OnLaserActiveChanged += SetLaserActiveState;
        MVGameControllerBase.GameEventManager.AvatarCommandsBuildMode.LaserCommands.OnUpdatePosition += UpdatePosition;
    }

    private void OnEnable()
    {
        cube.gameObject.SetActive(value: true);
    }

    private void OnDisable()
    {
        if (cube != null)
        {
            cube.gameObject.SetActive(value: false);
        }
    }

    private void Start()
    {
        lineRenderer.positionCount = 2;
        ChangeState(state);
    }

    private void LateUpdate() { }

    private IEnumerator DoDeactivateLaserAfterDuration()
    {
        float t = 0f;
        while (isActive && t < activeDuration)
        {
            t += Time.deltaTime;
            yield return 0;
        }
        activeDuration = 0f;
        isActive = false;
    }

    private void ApplyMaterialForState()
    {
        currentCubeMaterial = MVGameControllerBase.MaterialLoader.CubeModelMaterial;
        MVMaterial material = MVGameControllerBase.Game.MaterialRepository.GetMaterial(currentCubeMaterialId);
        switch (state)
        {
        case LaserPointerState.Idle:
            CubeRenderer.sharedMaterial = currentCubeMaterial;
            CubeMeshFilter.sharedMesh = material.Mesh;
            break;
        case LaserPointerState.Inserting:
            CubeRenderer.sharedMaterial = insertingMaterial;
            beamColor = beamObjectColor;
            break;
        case LaserPointerState.EditingCube:
            CubeRenderer.sharedMaterial = currentCubeMaterial;
            CubeMeshFilter.sharedMesh = material.Mesh;
            beamColor = beamEditColor;
            break;
        case LaserPointerState.Transforming:
            CubeRenderer.sharedMaterial = transformingMaterial;
            beamColor = beamObjectColor;
            break;
        case LaserPointerState.DeletingCubes:
            CubeRenderer.sharedMaterial = deleteMaterial;
            beamColor = beamDeleteColor;
            break;
        case LaserPointerState.PaintCubes:
            CubeRenderer.sharedMaterial = currentCubeMaterial;
            CubeMeshFilter.sharedMesh = material.Mesh;
            beamColor = beamEditColor;
            break;
        case LaserPointerState.SprayCubes:
            CubeRenderer.sharedMaterial = currentCubeMaterial;
            CubeMeshFilter.sharedMesh = material.Mesh;
            beamColor = beamEditColor;
            break;
        }
    }

    protected void SyncState(Dictionary<object, object> newState)
    {
        if (!newState.ContainsKey("type"))
        {
            newState.Add("type", 0);
        }
        currentItem.Value = newState;
    }

    protected void IntervalSyncState(Dictionary<object, object> newState, float interval)
    {
        foreach (KeyValuePair<object, object> item in newState)
        {
            syncBuffer[item.Key] = item.Value;
        }
        if (lastSyncTime + interval < Time.time)
        {
            Dictionary<object, object> newState2 = new Dictionary<object, object>(syncBuffer);
            lastSyncTime = Time.time;
            SyncState(newState2);
            syncBuffer.Clear();
        }
    }
}
