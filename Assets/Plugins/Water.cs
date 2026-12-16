using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class Water : MonoBehaviour
{
    private static bool InsideWater;
    public WaterMode waterMode;
    public bool disablePixelLights = true;
    public bool isCameraAboveWater = true;
    public int textureSize = 256;
    public float clipPlaneOffset = 0.07f;
    private Dictionary<object, object> reflectionCameras = new Dictionary<object, object>();
    private RenderTexture reflectionTexture;
    private WaterMode hardwareWaterSupport;
    private int oldReflectionTextureSize;
    private bool isLethal;
    [SerializeField]
    private Texture m_WaterBumpTexture;
    [SerializeField]
    private Texture m_LethalBumpTexture;
    [SerializeField]
    private Color m_WaterHorizon;
    [SerializeField]
    private Color m_LethalHorizon;
    [SerializeField]
    private Renderer meshRenderer;

    public Renderer Renderer => meshRenderer;
    public bool IsLethal { get => default; set { } }
    public Color WaterHorizon { get => default; set { } }

    public enum WaterMode
    {
        Simple = 0,
        Reflective = 1
    }

    public Water() { }

    public void OnWillRenderObject() { }
    private void SetLethal(bool isLethal) { }

    private bool IsNanCheck(Vector3 v)
    {
        if (float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z))
        {
            return true;
        }
        return false;
    }

    private void OnDisable() { }

    private void Update()
    {
        if ((bool)meshRenderer)
        {
            Material sharedMaterial = meshRenderer.sharedMaterial;
            if ((bool)sharedMaterial)
            {
                Vector4 vector = sharedMaterial.GetVector("WaveSpeed");
                float num = sharedMaterial.GetFloat("_WaveScale");
                Vector4 value = new Vector4(num, num, num * 0.4f, num * 0.45f);
                double num2 = (double)Time.timeSinceLevelLoad / 20.0;
                Vector4 value2 = new Vector4((float)Math.IEEERemainder((double)(vector.x * value.x) * num2, 1.0), (float)Math.IEEERemainder((double)(vector.y * value.y) * num2, 1.0), (float)Math.IEEERemainder((double)(vector.z * value.z) * num2, 1.0), (float)Math.IEEERemainder((double)(vector.w * value.w) * num2, 1.0));
                sharedMaterial.SetVector("_WaveOffset", value2);
                sharedMaterial.SetVector("_WaveScale4", value);
                Vector3 size = meshRenderer.bounds.size;
                Matrix4x4 value3 = Matrix4x4.TRS(s: new Vector3(size.x * value.x, size.z * value.y, 1f), pos: new Vector3(value2.x, value2.y, 0f), q: Quaternion.identity);
                sharedMaterial.SetMatrix("_WaveMatrix", value3);
                value3 = Matrix4x4.TRS(s: new Vector3(size.x * value.z, size.z * value.w, 1f), pos: new Vector3(value2.z, value2.w, 0f), q: Quaternion.identity);
                sharedMaterial.SetMatrix("_WaveMatrix2", value3);
            }
        }
    }

    private void UpdateCameraModes(Camera src, Camera dest)
    {
        if (dest == null)
        {
            return;
        }
        dest.clearFlags = src.clearFlags;
        dest.backgroundColor = src.backgroundColor;
        if (src.clearFlags == CameraClearFlags.Skybox)
        {
            Skybox skybox = src.GetComponent(typeof(Skybox)) as Skybox;
            Skybox skybox2 = dest.GetComponent(typeof(Skybox)) as Skybox;
            if (!skybox || !skybox.material)
            {
                skybox2.enabled = false;
            }
            else
            {
                skybox2.enabled = true;
                skybox2.material = skybox.material;
            }
        }
        dest.farClipPlane = src.farClipPlane;
        dest.nearClipPlane = src.nearClipPlane;
        dest.orthographic = src.orthographic;
        dest.fieldOfView = src.fieldOfView;
        dest.aspect = src.aspect;
        dest.orthographicSize = src.orthographicSize;
    }

    private void CreateWaterObjects(Camera currentCamera, out Camera reflectionCamera, out Camera refractionCamera) { reflectionCamera = default; refractionCamera = default; }

    private WaterMode GetWaterMode()
    {
        if (hardwareWaterSupport < waterMode)
        {
            return hardwareWaterSupport;
        }
        return waterMode;
    }

    private WaterMode FindHardwareWaterSupport()
    {
        if (!meshRenderer)
        {
            return WaterMode.Simple;
        }
        Material sharedMaterial = meshRenderer.sharedMaterial;
        if (!sharedMaterial)
        {
            return WaterMode.Simple;
        }
        string text = sharedMaterial.GetTag("WATERMODE", searchFallbacks: false);
        if (text == "Reflective")
        {
            return WaterMode.Reflective;
        }
        return WaterMode.Simple;
    }

    private static float sgn(float a)
    {
        if (a > 0f)
        {
            return 1f;
        }
        if (a < 0f)
        {
            return -1f;
        }
        return 0f;
    }

    private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign) { return default; }

    private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
    {
        Vector4 b = projection.inverse * new Vector4(sgn(clipPlane.x), sgn(clipPlane.y), 1f, 1f);
        Vector4 vector = clipPlane * (2f / Vector4.Dot(clipPlane, b));
        projection[2] = vector.x - projection[3];
        projection[6] = vector.y - projection[7];
        projection[10] = vector.z - projection[11];
        projection[14] = vector.w - projection[15];
    }

    private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
    {
        reflectionMat.m00 = 1f - 2f * plane[0] * plane[0];
        reflectionMat.m01 = -2f * plane[0] * plane[1];
        reflectionMat.m02 = -2f * plane[0] * plane[2];
        reflectionMat.m03 = -2f * plane[3] * plane[0];
        reflectionMat.m10 = -2f * plane[1] * plane[0];
        reflectionMat.m11 = 1f - 2f * plane[1] * plane[1];
        reflectionMat.m12 = -2f * plane[1] * plane[2];
        reflectionMat.m13 = -2f * plane[3] * plane[1];
        reflectionMat.m20 = -2f * plane[2] * plane[0];
        reflectionMat.m21 = -2f * plane[2] * plane[1];
        reflectionMat.m22 = 1f - 2f * plane[2] * plane[2];
        reflectionMat.m23 = -2f * plane[3] * plane[2];
        reflectionMat.m30 = 0f;
        reflectionMat.m31 = 0f;
        reflectionMat.m32 = 0f;
        reflectionMat.m33 = 1f;
    }
}
