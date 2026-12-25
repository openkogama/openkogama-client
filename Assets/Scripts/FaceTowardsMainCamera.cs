using System;
using UnityEngine;

public class FaceTowardsMainCamera : MonoBehaviour
{
    [SerializeField]
    private Vector3 setRotation = new Vector3(90f, 0f, 0f);

    public FaceTowardsMainCamera() { }

    private void LateUpdate()
    {
        transform.LookAt(MVGameControllerBase.MainCameraManager.MainCamera.transform);
        transform.Rotate(setRotation);
    }
}
