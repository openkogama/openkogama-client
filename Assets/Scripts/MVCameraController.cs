using System;
using System.Collections.Generic;

public class MVCameraController
{
    private CameraStack cameraStack;

    public MVCameraBase CurCamera => cameraStack.CurCamera;

    public bool HasEars
    {
        get
        {
            if (cameraStack.CurCamera != null)
            {
                switch (cameraStack.CurCamera.CameraType)
                {
                case CameraType.ThirdPerson:
                case CameraType.LobbyState:
                case CameraType.VehicleCamera:
                case CameraType.GhostCamera:
                case CameraType.DeadCamera:
                    return true;
                }
            }
            return false;
        }
    }

    private class CameraStack
    {
        private readonly List<MVCameraBase> activeCameras = new List<MVCameraBase>();
        private readonly Dictionary<CameraType, MVCameraBase> cameras = new Dictionary<CameraType, MVCameraBase>();

        public MVCameraBase CurCamera
        {
            get
            {
                if (activeCameras.Count == 0)
                {
                    return null;
                }
                return activeCameras[activeCameras.Count - 1];
            }
        }

        public CameraStack(List<MVCameraBase> camerasList, MVCameraController cameraController)
        {
            foreach (MVCameraBase cameras in camerasList)
            {
                this.cameras.Add(cameras.CameraType, cameras);
            }
        }

        public void Activate()
        {
            foreach (MVCameraBase value in cameras.Values)
            {
                value.Activate();
            }
        }

        public void Deactivate()
        {
            foreach (MVCameraBase value in cameras.Values)
            {
                value.Deactivate();
            }
        }

        public void UpdateCamera(MVCameraController cameraController, ProtectedTransform protectedTransform)
        {
            CurCamera.UpdateCamera(cameraController, protectedTransform);
        }

        public void SetCamera(CameraType cameraType, MVCameraController cameraController)
        {
            EnterCamera(cameras[cameraType], cameraController);
        }

        public void SetCamera(MVCameraBase newCamera, MVCameraController cameraController)
        {
            EnterCamera(newCamera, cameraController);
        }

        private void EnterCamera(MVCameraBase newCamera, MVCameraController cameraController)
        {
            ClearStack(cameraController);
            ActivateAndEnterCamera(newCamera, cameraController);
        }

        private void ActivateAndEnterCamera(MVCameraBase cameraBase, MVCameraController cameraController)
        {
            activeCameras.Add(cameraBase);
            MVGameControllerBase.MainCameraManager.OnIgnoreInputTypes += CurCamera.camController_onIgnoreInputTypes;
            CurCamera.Enter(cameraController);
            MVGameControllerBase.MainCameraManager.UpdateAudioListener();
        }

        private void ClearStack(MVCameraController cameraController)
        {
            for (int num = activeCameras.Count - 1; num >= 0; num--)
            {
                activeCameras[num].Exit(cameraController);
                MVGameControllerBase.MainCameraManager.OnIgnoreInputTypes -= activeCameras[num].camController_onIgnoreInputTypes;
                activeCameras.RemoveAt(num);
            }
        }

        public T GetCamera<T>() where T : MVCameraBase
        {
            foreach (KeyValuePair<CameraType, MVCameraBase> camera in cameras)
            {
                if (camera.Value.GetType() == typeof(T))
                {
                    return (T)camera.Value;
                }
            }
            return (T)null;
        }

        public void PushCamera(CameraType cameraType, MVCameraController cameraController)
        {
            PushCamera(cameras[cameraType], cameraController);
        }

        public void PushCamera(MVCameraBase cameraBase, MVCameraController cameraController)
        {
            int count = activeCameras.Count;
            if (count > 0)
            {
                activeCameras[count - 1].Suspend(cameraController);
            }
            ActivateAndEnterCamera(cameraBase, cameraController);
        }

        public void RemoveCamera(CameraType cameraType, MVCameraController cameraController)
        {
            RemoveCamera(cameras[cameraType], cameraController);
        }

        public void RemoveCamera(MVCameraBase cameraBase, MVCameraController cameraController)
        {
            int num = activeCameras.Count - 1;
            for (int num2 = num; num2 >= 0; num2--)
            {
                if (activeCameras[num2] == cameraBase)
                {
                    activeCameras[num2].Exit(cameraController);
                    MVGameControllerBase.MainCameraManager.OnIgnoreInputTypes -= CurCamera.camController_onIgnoreInputTypes;
                    activeCameras.RemoveAt(num2);
                    if (num2 == num && num2 > 0)
                    {
                        activeCameras[num2 - 1].Resume(cameraController);
                    }
                    break;
                }
            }
        }
    }

    public MVCameraController() { }

    public T GetCamera<T>() where T : MVCameraBase
    {
        return cameraStack.GetCamera<T>();
    }

    public void Initialize(List<MVCameraBase> cameraBases)
    {
        cameraStack = new CameraStack(cameraBases, this);
    }

    public void Activate()
    {
        cameraStack.Activate();
    }

    public void Deactivate()
    {
        cameraStack.Deactivate();
    }

    public void Respawn()
    {
        cameraStack.CurCamera.Reset();
    }

    public void SetCamera(CameraType cameraType)
    {
        cameraStack.SetCamera(cameraType, this);
    }

    public void SetCamera(MVCameraBase cameraBase)
    {
        cameraStack.SetCamera(cameraBase, this);
    }

    public void PushCamera(CameraType cameraType)
    {
        cameraStack.PushCamera(cameraType, this);
    }

    public void PushCamera(MVCameraBase cameraBase)
    {
        cameraStack.PushCamera(cameraBase, this);
    }

    public void RemoveCamera(CameraType cameraType)
    {
        cameraStack.RemoveCamera(cameraType, this);
    }

    public void RemoveCamera(MVCameraBase cameraBase)
    {
        cameraStack.RemoveCamera(cameraBase, this);
    }

    public void UpdateCamera(ProtectedTransform protectedTransform)
    {
        cameraStack.UpdateCamera(this, protectedTransform);
    }
}
