using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTGizmosEngine : MonoSingleton<RTG.RTGizmosEngine>, IHoverableSceneEntityContainer
    {
        [SerializeField]
        private EditorToolbar _mainToolbar;
        [SerializeField]
        private GizmoEngineSettings _settings;
        private GizmosEnginePipelineStage _pipelineStage;
        private Gizmo _draggedGizmo;
        private bool _justReleasedDrag;
        private Gizmo _hoveredGizmo;
        private GizmoHoverInfo _gizmoHoverInfo;
        private List<Gizmo> _gizmos;
        private List<Camera> _renderCameras;
        [SerializeField]
        private MoveGizmoSettings2D _moveGizmoSettings2D;
        [SerializeField]
        private MoveGizmoSettings3D _moveGizmoSettings3D;
        [SerializeField]
        private MoveGizmoLookAndFeel2D _moveGizmoLookAndFeel2D;
        [SerializeField]
        private MoveGizmoLookAndFeel3D _moveGizmoLookAndFeel3D;
        [SerializeField]
        private MoveGizmoHotkeys _moveGizmoHotkeys;
        [SerializeField]
        private ObjectTransformGizmoSettings _objectMoveGizmoSettings;
        [SerializeField]
        private RotationGizmoSettings3D _rotationGizmoSettings3D;
        [SerializeField]
        private RotationGizmoLookAndFeel3D _rotationGizmoLookAndFeel3D;
        [SerializeField]
        private ObjectTransformGizmoSettings _objectRotationGizmoSettings;
        [SerializeField]
        private ScaleGizmoSettings3D _scaleGizmoSettings3D;
        [SerializeField]
        private ScaleGizmoLookAndFeel3D _scaleGizmoLookAndFeel3D;
        [SerializeField]
        private ScaleGizmoHotkeys _scaleGizmoHotkeys;
        [SerializeField]
        private ObjectTransformGizmoSettings _objectScaleGizmoSettings;
        [SerializeField]
        private UniversalGizmoConfig _universalGizmoConfig;
        [SerializeField]
        private UniversalGizmoSettings2D _universalGizmoSettings2D;
        [SerializeField]
        private UniversalGizmoSettings3D _universalGizmoSettings3D;
        [SerializeField]
        private UniversalGizmoLookAndFeel2D _universalGizmoLookAndFeel2D;
        [SerializeField]
        private UniversalGizmoLookAndFeel3D _universalGizmoLookAndFeel3D;
        [SerializeField]
        private UniversalGizmoHotkeys _universalGizmoHotkeys;
        [SerializeField]
        private ObjectTransformGizmoSettings _objectUniversalGizmoSettings;

        public GizmoEngineSettings Settings { get => default; }
        public GizmosEnginePipelineStage PipelineStage { get => default; }
        public Camera RenderStageCamera { get => default; }
        public bool HasHoveredSceneEntity { get => default; }
        public bool IsAnyGizmoHovered { get => default; }
        public Gizmo HoveredGizmo { get => default; }
        public Gizmo DraggedGizmo { get => default; }
        public bool JustReleasedDrag { get => default; }
        public int NumRenderCameras { get => default; }
        public MoveGizmoSettings2D MoveGizmoSettings2D { get => default; }
        public MoveGizmoSettings3D MoveGizmoSettings3D { get => default; }
        public MoveGizmoLookAndFeel2D MoveGizmoLookAndFeel2D { get => default; }
        public MoveGizmoLookAndFeel3D MoveGizmoLookAndFeel3D { get => default; }
        public MoveGizmoHotkeys MoveGizmoHotkeys { get => default; }
        public ObjectTransformGizmoSettings ObjectMoveGizmoSettings { get => default; }
        public RotationGizmoSettings3D RotationGizmoSettings3D { get => default; }
        public RotationGizmoLookAndFeel3D RotationGizmoLookAndFeel3D { get => default; }
        public ObjectTransformGizmoSettings ObjectRotationGizmoSettings { get => default; }
        public ScaleGizmoSettings3D ScaleGizmoSettings3D { get => default; }
        public ScaleGizmoLookAndFeel3D ScaleGizmoLookAndFeel3D { get => default; }
        public ScaleGizmoHotkeys ScaleGizmoHotkeys { get => default; }
        public ObjectTransformGizmoSettings ObjectScaleGizmoSettings { get => default; }
        public UniversalGizmoSettings2D UniversalGizmoSettings2D { get => default; }
        public UniversalGizmoSettings3D UniversalGizmoSettings3D { get => default; }
        public UniversalGizmoLookAndFeel2D UniversalGizmoLookAndFeel2D { get => default; }
        public UniversalGizmoLookAndFeel3D UniversalGizmoLookAndFeel3D { get => default; }
        public UniversalGizmoHotkeys UniversalGizmoHotkeys { get => default; }
        public ObjectTransformGizmoSettings ObjectUniversalGizmoSettings { get => default; }

        public event GizmoEngineCanDoHoverUpdateHandler CanDoHoverUpdate;

        public RTGizmosEngine() { }

        public void AddRenderCamera(Camera camera) { }
        public bool IsRenderCamera(Camera camera) { return default; }
        public void RemoveRenderCamera(Camera camera) { }
        public Gizmo CreateGizmo() { return default; }
        public void RemoveGizmo(Gizmo gizmo) { }
        public MoveGizmo CreateMoveGizmo() { return default; }
        public ObjectTransformGizmo CreateObjectMoveGizmo() { return default; }
        public RotationGizmo CreateRotationGizmo() { return default; }
        public ObjectTransformGizmo CreateObjectRotationGizmo() { return default; }
        public ScaleGizmo CreateScaleGizmo() { return default; }
        public ObjectTransformGizmo CreateObjectScaleGizmo() { return default; }
        public UniversalGizmo CreateUniversalGizmo() { return default; }
        public ObjectTransformGizmo CreateObjectUniversalGizmo() { return default; }
        public void Update_SystemCall() { }
        public GizmoHandleHoverData GetGizmoHandleHoverData(Gizmo gizmo) { return default; }
        public void Render_SystemCall(Camera renderCamera) { }
        private void SortHandleHoverDataCollection(List<GizmoHandleHoverData> hoverDataCollection, Vector3 inputDevicePos) { }
        private void RegisterGizmo(Gizmo gizmo) { }
        private void UnregisterGizmo(Gizmo gizmo) { }
        private void OnGUI() { }
        private void OnGizmoDragBegin(Gizmo gizmo, int handleId) { }
        private void OnGizmoDragEnd(Gizmo gizmo, int handleId) { }
    }
}
