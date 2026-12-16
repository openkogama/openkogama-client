using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTGizmosEngine : MonoSingleton<RTG.RTGizmosEngine>, IHoverableSceneEntityContainer
    {
        [SerializeField]
        private EditorToolbar _mainToolbar = new EditorToolbar(new EditorToolbarTab[]
        {
            new EditorToolbarTab("General", "General gizmo engine settings."),
            new EditorToolbarTab("Scene gizmo", "Scene gizmo specific settings."),
            new EditorToolbarTab("Move gizmo", "Allows you to change move gizmo settings."),
            new EditorToolbarTab("Rotation gizmo", "Allows you to change rotation settings."),
            new EditorToolbarTab("Scale gizmo", "Allows you to change scale gizmo settings."),
            new EditorToolbarTab("Universal gizmo", "Allows you to change universal gizmo settings.")
        }, 6, Color.green);
        [SerializeField]
        private GizmoEngineSettings _settings = new GizmoEngineSettings();
        private GizmosEnginePipelineStage _pipelineStage;
        private Gizmo _draggedGizmo;
        private bool _justReleasedDrag;
        private Gizmo _hoveredGizmo;
        private GizmoHoverInfo _gizmoHoverInfo;
        private List<Gizmo> _gizmos = new List<Gizmo>();
        private List<Camera> _renderCameras = new List<Camera>();
        [SerializeField]
        private MoveGizmoSettings2D _moveGizmoSettings2D = new MoveGizmoSettings2D();
        [SerializeField]
        private MoveGizmoSettings3D _moveGizmoSettings3D = new MoveGizmoSettings3D();
        [SerializeField]
        private MoveGizmoLookAndFeel2D _moveGizmoLookAndFeel2D = new MoveGizmoLookAndFeel2D();
        [SerializeField]
        private MoveGizmoLookAndFeel3D _moveGizmoLookAndFeel3D = new MoveGizmoLookAndFeel3D();
        [SerializeField]
        private MoveGizmoHotkeys _moveGizmoHotkeys = new MoveGizmoHotkeys();
        [SerializeField]
        private ObjectTransformGizmoSettings _objectMoveGizmoSettings = new ObjectTransformGizmoSettings();
        [SerializeField]
        private RotationGizmoSettings3D _rotationGizmoSettings3D = new RotationGizmoSettings3D();
        [SerializeField]
        private RotationGizmoLookAndFeel3D _rotationGizmoLookAndFeel3D = new RotationGizmoLookAndFeel3D();
        [SerializeField]
        private ObjectTransformGizmoSettings _objectRotationGizmoSettings = new ObjectTransformGizmoSettings();
        [SerializeField]
        private ScaleGizmoSettings3D _scaleGizmoSettings3D = new ScaleGizmoSettings3D();
        [SerializeField]
        private ScaleGizmoLookAndFeel3D _scaleGizmoLookAndFeel3D = new ScaleGizmoLookAndFeel3D();
        [SerializeField]
        private ScaleGizmoHotkeys _scaleGizmoHotkeys = new ScaleGizmoHotkeys();
        [SerializeField]
        private ObjectTransformGizmoSettings _objectScaleGizmoSettings = new ObjectTransformGizmoSettings();
        [SerializeField]
        private UniversalGizmoConfig _universalGizmoConfig = new UniversalGizmoConfig();
        [SerializeField]
        private UniversalGizmoSettings2D _universalGizmoSettings2D = new UniversalGizmoSettings2D();
        [SerializeField]
        private UniversalGizmoSettings3D _universalGizmoSettings3D = new UniversalGizmoSettings3D();
        [SerializeField]
        private UniversalGizmoLookAndFeel2D _universalGizmoLookAndFeel2D = new UniversalGizmoLookAndFeel2D();
        [SerializeField]
        private UniversalGizmoLookAndFeel3D _universalGizmoLookAndFeel3D = new UniversalGizmoLookAndFeel3D();
        [SerializeField]
        private UniversalGizmoHotkeys _universalGizmoHotkeys = new UniversalGizmoHotkeys();
        [SerializeField]
        private ObjectTransformGizmoSettings _objectUniversalGizmoSettings = new ObjectTransformGizmoSettings();

        public GizmoEngineSettings Settings => _settings;
        public GizmosEnginePipelineStage PipelineStage => _pipelineStage;
        public Camera RenderStageCamera { get => default; }
        public bool HasHoveredSceneEntity { get => default; }
        public bool IsAnyGizmoHovered { get => default; }
        public Gizmo HoveredGizmo => _hoveredGizmo;
        public Gizmo DraggedGizmo => _draggedGizmo;
        public bool JustReleasedDrag => _justReleasedDrag;
        public int NumRenderCameras { get => default; }
        public MoveGizmoSettings2D MoveGizmoSettings2D => _moveGizmoSettings2D;
        public MoveGizmoSettings3D MoveGizmoSettings3D => _moveGizmoSettings3D;
        public MoveGizmoLookAndFeel2D MoveGizmoLookAndFeel2D => _moveGizmoLookAndFeel2D;
        public MoveGizmoLookAndFeel3D MoveGizmoLookAndFeel3D => _moveGizmoLookAndFeel3D;
        public MoveGizmoHotkeys MoveGizmoHotkeys => _moveGizmoHotkeys;
        public ObjectTransformGizmoSettings ObjectMoveGizmoSettings => _objectMoveGizmoSettings;
        public RotationGizmoSettings3D RotationGizmoSettings3D => _rotationGizmoSettings3D;
        public RotationGizmoLookAndFeel3D RotationGizmoLookAndFeel3D => _rotationGizmoLookAndFeel3D;
        public ObjectTransformGizmoSettings ObjectRotationGizmoSettings => _objectRotationGizmoSettings;
        public ScaleGizmoSettings3D ScaleGizmoSettings3D => _scaleGizmoSettings3D;
        public ScaleGizmoLookAndFeel3D ScaleGizmoLookAndFeel3D => _scaleGizmoLookAndFeel3D;
        public ScaleGizmoHotkeys ScaleGizmoHotkeys => _scaleGizmoHotkeys;
        public ObjectTransformGizmoSettings ObjectScaleGizmoSettings => _objectScaleGizmoSettings;
        public UniversalGizmoSettings2D UniversalGizmoSettings2D => _universalGizmoSettings2D;
        public UniversalGizmoSettings3D UniversalGizmoSettings3D => _universalGizmoSettings3D;
        public UniversalGizmoLookAndFeel2D UniversalGizmoLookAndFeel2D => _universalGizmoLookAndFeel2D;
        public UniversalGizmoLookAndFeel3D UniversalGizmoLookAndFeel3D => _universalGizmoLookAndFeel3D;
        public UniversalGizmoHotkeys UniversalGizmoHotkeys => _universalGizmoHotkeys;
        public ObjectTransformGizmoSettings ObjectUniversalGizmoSettings => _objectUniversalGizmoSettings;

        public event GizmoEngineCanDoHoverUpdateHandler CanDoHoverUpdate;

        public RTGizmosEngine() { }

        public void AddRenderCamera(Camera camera)
        {
            if (!_renderCameras.Contains(camera))
            {
                _renderCameras.Add(camera);
            }
        }

        public bool IsRenderCamera(Camera camera) { return default; }
        public void RemoveRenderCamera(Camera camera) { }
        public Gizmo CreateGizmo() { return default; }

        public void RemoveGizmo(Gizmo gizmo)
        {
            UnregisterGizmo(gizmo);
        }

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

        private void OnGizmoDragBegin(Gizmo gizmo, int handleId)
        {
            _draggedGizmo = gizmo;
        }

        private void OnGizmoDragEnd(Gizmo gizmo, int handleId)
        {
            _draggedGizmo = null;
            _justReleasedDrag = true;
        }
    }
}
