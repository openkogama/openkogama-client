using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.Events;

public class MVWorldObjectClient : MVWorldObject
{
    public UnityAction<MVWorldObjectClient, PositionChangedEventArgs> PositionChanged;
    public UnityAction<MVWorldObjectClient, RotationChangedEventArgs> RotationChanged;
    public UnityAction<MVWorldObjectClient, ScaleChangedEventArgs> ScaleChanged;
    public UnityAction<MVWorldObjectClient, SelectedEventArgs> SelectedChanged;
    protected bool isCastingShadows;
    protected static int woShadowCastersCount;
    protected static int woMaxShadowCasters;
    private int goId;
    protected string name;
    protected GameObject gameObject;
    protected Collider collider;
    protected Transform transform;
    protected InteractionDataHandlerBase interactionDataHandlerBase;
    protected ObjectPrefab component;
    private MVGroup group;
    private bool selected;
    protected SelectedConnector selectedConnector;
    protected GameObject inputConnectorObject;
    protected GameObject outputConnectorObject;
    protected GameObject objectConnectorObject;
    protected InteractionFlags interactionFlags;
    protected InteractionFlags eliteRequiredFlags;
    protected LayerFlags previewLayerMask;
    private MVRuntimeDataVariables runtimeDataVariables;
    private bool initializedFromInventory;

    public override Vector3 Position { get => default; set { } }
    public override Quaternion Rotation { get => default; set { } }
    public Vector3 EulerAngles { get => default; set { } }
    public override Vector3 Scale { get => default; set { } }
    public virtual new Vector3 WorldPosition { get => default; set { } }
    public virtual bool IsTransformDefined { get => default; }
    public new Quaternion WorldRotation { get => default; set { } }
    public Vector3 WorldEulerAngles { get => default; set { } }
    public virtual Vector3 SyncPos { get => default; set { } }
    public virtual Quaternion SyncRot { get => default; set { } }
    public MVGroup Group { get => default; set { } }
    public bool Selected { get => default; protected set { } }
    public HashSet<int> WorldIDsRecursive { get => default; }
    public virtual Vector3 WorldPivot { get => default; }
    public override bool HasInputConnector { get => default; }
    public override bool HasOutputConnector { get => default; }
    public override bool HasObjectConnector { get => default; }
    public InteractionFlags InteractionFlags { get => default; set { } }
    public LayerFlags PreviewLayerMask { get => default; }
    public PlayInteractionType PlayInteractionType { get; set; }
    public int GameObjectID { get => default; }
    public GameObject GameObject { get => default; }
    public ObjectPrefab Component { get => default; }
    public Collider Collider { get => default; }
    public Transform Transform { get => default; }
    public InteractionDataHandlerBase InteractionDataHandlerBase { get => default; }
    public SelectedConnector SelectedConnector { get => default; }
    public virtual Vector3 InputConnectorOffset { get => default; }
    public virtual Vector3 OutputConnectorOffset { get => default; }
    public virtual Vector3 ObjectConnectorOffset { get => default; }
    public virtual Quaternion InputConnectorRotation { get => default; }
    public virtual Quaternion OutputConnectorRotation { get => default; }
    public virtual Quaternion ObjectConnectorRotation { get => default; }
    public MVRuntimeDataVariables RuntimeDataVariables { get => default; }
    public override Dictionary<object, object> RunTimeData { get => default; set { } }
    public virtual MVWorldObjectDocumentationType DocumentationType { get => default; private set { } }
    public virtual bool Visible { get => default; set { } }

    public delegate void CallBackDelegate(MVWorldObjectClient woc);

    private struct TransformData
    {
        public Vector3 position;
        public Quaternion rotation;
    }

    public MVWorldObjectClient(Dictionary<object, object> data, GameObject prefabObject, Dictionary<int, MVWorldObjectClient> worldObjects) { }
    public MVWorldObjectClient(Dictionary<object, object> data, ObjectPrefab prefabObject, Dictionary<int, MVWorldObjectClient> worldObjects) { }
    public MVWorldObjectClient(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) { }
    static MVWorldObjectClient() { }

    public virtual void PositionChangedNotify() { }
    private GameObject InstantiatePrefab(GameObject prefabObject, TransformData transformData) { return default; }
    private ObjectPrefab InstantiatePrefab(ObjectPrefab prefabObject, TransformData transformData) { return default; }
    public bool HasInteractionFlag(InteractionFlags flag) { return default; }
    public bool HasEliteRequiredFlag(InteractionFlags flag) { return default; }
    private void SetupBusinessLogic() { }
    private TransformData GetTransformData(Dictionary<object, object> data) { return default; }
    private void ApplyData(Dictionary<object, object> data) { }
    private void CreateWorldObject(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) { }
    public MVWorldObjectClient GetHitInteractionHandlingWO() { return default; }
    public virtual void TraverseRecursiveTail(CallBackDelegate callBack) { }
    public virtual bool CompareWithKoGaMaPackage(MVWorldObjectClient wo, KoGaMaPackageClient koGaMaPackageClient, ref int insertedByProfileId) { return default; }
    public virtual void Compare(MVWorldObjectClient wo, bool visibleCubesOnly, ref int matchingCubeCount, ref int investigatedCubeCount) { }
    public virtual MVWorldObjectClient Clone(int ownerActorNumber, int cloneGroupId, CloneBookkeeping cloneBookkeeping, Dictionary<int, MVWorldObjectClient> worldObjects, Dictionary<int, RuntimePrototypeCubeModel> prototypes) { return default; }
    public virtual void SetWorldObjectToPurchased() { }
    public void SetNetworkObject(bool local) { }
    public virtual void Initialize() { }
    public void InventoryInitialize() { }
    public virtual void InitializeInventory() { }
    public virtual void PlayModeInitialize() { }
    public virtual void SetupTierInventory() { }
    public virtual void UnSetupTierInventory() { }
    public virtual void Destroy() { }
    public virtual void OnDataUpdate() { }
    public virtual void OnRunTimeDataUpdate() { }
    public virtual bool OnEnterObject(EditorStateMachine e) { return default; }
    public virtual bool OnExitObject(EditorStateMachine e) { return default; }
    protected virtual void OnSelectedChanged(bool selected) { }
    public virtual bool ValidateObjectLinkTarget(MVWorldObjectClient wo) { return default; }
    public void SendPackage(Dictionary<object, object> package) { }
    public virtual void ReceivePackage(MVPlayer p, Dictionary<object, object> package) { }
    public virtual void ReceiveInteractionPackage(InteractionData interactionStruct, MVPlayer p) { }
    private void CreateConnectors() { }
    public void RuntimeDataUpdate(Dictionary<object, object> dataDelta) { }
    public override void PartialUpdateWOData(Dictionary<object, object> woData) { }
    public override void PartialRemoveFromWOData(Dictionary<object, object> entriesToRemove) { }
    public virtual void HandleInput(NetworkInputActionCodes actionCode, NetworkInputKeyCodes keyCode) { }
    public virtual Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    public virtual bool OnClickHandler(EditorStateMachine esm, Collider collider) { return default; }
    public Vector3 GetInputConnectorPos() { return default; }
    public Vector3 GetOutputConnectorPos() { return default; }
    public Vector3 GetObjectConnectorPos() { return default; }
    public bool IsPointOverInputConnector(Vector3 mousePoint) { return default; }
    public bool IsPointOverOutputConnector(Vector3 mousePoint) { return default; }
    public virtual void HighlightConnector(bool state) { }
    private bool DoesScreenPointHitCollider(Vector3 point, Collider collider) { return default; }
    public virtual Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    public Vector3[] GetBoundsCornersLocal(BoundsContext boundsContext) { return default; }
    public Vector3[] GetBoundsCornersWorld(BoundsContext boundsContext) { return default; }
    public virtual void Select() { }
    public virtual void Select(Color color) { }
    public virtual void DeSelect() { }
    public virtual void AddPreviewBox() { }
    public virtual void AddSelectionBox() { }
    protected GameObject CreateBox(string name, float scale) { return default; }
    public virtual void RemoveSelectionBox() { }
    public virtual void RemovePreviewBox() { }
    protected virtual void HideConnectors() { }
    protected virtual void ShowConnectors() { }
    public virtual bool Delete(MVWorldObjectClientManager worldObjectClientManager, ref string errorText) { return default; }
    public void SetName() { }
    public override string ToString() { return default; }
    public virtual Vector3 GetTargetPosition() { return default; }
    public float ComputeObjectRadius() { return default; }
    public float ComputeObjectSqrRadius() { return default; }
    public void RotateAround(Vector3 pivot, Vector3 axis, float angle) { }
    public void RotateAroundLocal(Vector3 pivot, RotationMode rotationMode, float angle) { }
    private Vector3 GetLocalAxis(RotationMode rotationMode) { return default; }
    public void ResetRotation() { }
    public static void DestroyRecursive(MVWorldObjectClient wo) { }
    public virtual void DrawTransformGizmo() { }
    public virtual void OnContextMenu() { }
}
