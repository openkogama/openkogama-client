using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace RTG
{
    public class RTGApp : MonoSingleton<RTG.RTGApp>, IRLDApplication
    {
        private Camera _renderCamera;
        private RenderPipelineId _renderPipelineId;

        public RenderPipelineId RenderPipelineId => _renderPipelineId;
        public Camera RenderCamera => _renderCamera;

        public event RTGAppInitializedHandler Initialized;

        public RTGApp() { }

        private void OnCanCameraUseScrollWheel(YesNoAnswer answer)
        {
            if (MonoSingleton<RTScene>.Get.IsAnyUIElementHovered())
            {
                answer.No();
            }
            else
            {
                answer.Yes();
            }
        }

        private void OnCanCameraProcessInput(YesNoAnswer answer)
        {
            if (MonoSingleton<RTGizmosEngine>.Get.DraggedGizmo != null)
            {
                answer.No();
            }
            else
            {
                answer.Yes();
            }
        }

        private void OnCanUndoRedo(UndoRedoOpType undoRedoOpType, YesNoAnswer answer)
        {
            if (MonoSingleton<RTGizmosEngine>.Get.DraggedGizmo == null)
            {
                answer.Yes();
            }
            else
            {
                answer.No();
            }
        }

        private void OnCanDoGizmoHoverUpdate(YesNoAnswer answer)
        {
            answer.HasYes = true;
        }

        private void OnViewportsCameraAdded(Camera camera)
        {
            MonoSingleton<RTGizmosEngine>.Get.AddRenderCamera(camera);
        }

        private void OnViewportCameraRemoved(Camera camera)
        {
            MonoSingleton<RTGizmosEngine>.Get.RemoveRenderCamera(camera);
        }

        private void Start()
        {
            DetectRenderPipeline();
            MonoSingleton<RTUndoRedo>.Get.CanUndoRedo += OnCanUndoRedo;
            MonoSingleton<RTFocusCamera>.Get.CanProcessInput += OnCanCameraProcessInput;
            MonoSingleton<RTFocusCamera>.Get.CanUseScrollWheel += OnCanCameraUseScrollWheel;
            Singleton<RTCameraViewports>.Get.CameraAdded += OnViewportsCameraAdded;
            Singleton<RTCameraViewports>.Get.CameraRemoved += OnViewportCameraRemoved;
            MonoSingleton<RTScene>.Get.RegisterHoverableSceneEntityContainer(MonoSingleton<RTGizmosEngine>.Get);
            MonoSingleton<RTSceneGrid>.Get.Initialize_SystemCall();
            MonoSingleton<RTGizmosEngine>.Get.CanDoHoverUpdate += OnCanDoGizmoHoverUpdate;
            MonoSingleton<RTGizmosEngine>.Get.AddRenderCamera(MonoSingleton<RTFocusCamera>.Get.TargetCamera);
            RTMeshCompiler.CompileEntireScene();
            if (GraphicsSettings.currentRenderPipeline != null)
            {
                RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
                RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
            }
            if (Initialized != null)
            {
                Initialized();
            }
        }

        private void DetectRenderPipeline()
        {
            _renderPipelineId = RenderPipelineId.Standard;
            if (GraphicsSettings.currentRenderPipeline != null)
            {
                if (GraphicsSettings.currentRenderPipeline.GetType().Name.Contains("Universal"))
                {
                    _renderPipelineId = RenderPipelineId.URP;
                    return;
                }
                Debug.LogError("RLD: Unsupported render pipeline. Only Standard and URP pipelines are supported.");
                Debug.Break();
            }
        }

        private void Update()
        {
            MonoSingleton<RTInputDevice>.Get.Update_SystemCall();
            MonoSingleton<RTFocusCamera>.Get.Update_SystemCall();
            MonoSingleton<RTScene>.Get.Update_SystemCall();
            MonoSingleton<RTSceneGrid>.Get.Update_SystemCall();
            MonoSingleton<RTGizmosEngine>.Get.Update_SystemCall();
            MonoSingleton<RTUndoRedo>.Get.Update_SystemCall();
        }

        private void OnRenderObject()
        {
            if (_renderPipelineId == RenderPipelineId.Standard)
            {
                _renderCamera = Camera.current;
            }
            if (MonoSingleton<RTCameraBackground>.Get != null)
            {
                MonoSingleton<RTCameraBackground>.Get.Render_SystemCall(_renderCamera);
            }
            MonoSingleton<RTSceneGrid>.Get.Render_SystemCall(_renderCamera);
            MonoSingleton<RTGizmosEngine>.Get.Render_SystemCall(_renderCamera);
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            _renderCamera = camera;
        }

        private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera) { }

        private void OnDisable()
        {
            if (GraphicsSettings.currentRenderPipeline != null)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
                RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
            }
        }
    }
}
