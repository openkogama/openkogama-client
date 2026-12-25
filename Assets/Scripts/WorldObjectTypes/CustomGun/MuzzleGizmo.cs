using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.WorldObjectTypes.CustomGun
{
    internal class MuzzleGizmo : MonoBehaviour
    {
        private enum Handle
        {
            None,
            Move,
            Plane,
            Rotate
        }

        private const float ScreenSize = 0.16f;
        private const float RingRadius = 1.25f;
        private const float PlaneStart = 0.2f;
        private const float PlaneEnd = 0.45f;
        private const float PickDistance = 9f;
        private const int RingSegments = 64;
        private const int ConeSegments = 12;

        private static readonly Vector3[] axes = { Vector3.right, Vector3.up, Vector3.forward };
        private static readonly Color[] colors = { new Color(0.86f, 0.24f, 0.11f), new Color(0.6f, 0.95f, 0.28f), new Color(0.23f, 0.48f, 0.97f) };
        private static readonly Color selected = new Color(0.96f, 0.95f, 0.2f);

        private Transform target;
        private Material material;
        private Handle handle;
        private int axis;
        private bool dragging;
        private Vector3 grabbed;
        private Vector3 startPosition;
        private Quaternion startRotation;

        public static MuzzleGizmo Create(GameObject target)
        {
            GameObject gizmo = new GameObject("MuzzleGizmo");
            gizmo.SetActive(false);
            gizmo.transform.SetParent(target.transform, worldPositionStays: false);
            MuzzleGizmo muzzleGizmo = gizmo.AddComponent<MuzzleGizmo>();
            muzzleGizmo.target = target.transform;
            return muzzleGizmo;
        }

        public void SetEnabled(bool enabled)
        {
            dragging = false;
            handle = Handle.None;
            gameObject.SetActive(enabled);
        }

        private void Awake()
        {
            material = new Material(Shader.Find("Hidden/Internal-Colored")) { hideFlags = HideFlags.HideAndDontSave };
            material.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
            material.SetInt("_ZWrite", 0);
            material.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
        }

        private void OnDestroy()
        {
            Destroy(material);
        }

        private float Size(Camera camera)
        {
            float depth = Mathf.Max(0.01f, Vector3.Dot(target.position - camera.transform.position, camera.transform.forward));
            return depth * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2f * ScreenSize;
        }

        private void Update()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }
            if (!Input.GetMouseButton(0))
            {
                dragging = false;
            }
            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            if (dragging)
            {
                Drag(ray);
                return;
            }
            Pick(camera);
            if (handle != Handle.None && Input.GetMouseButtonDown(0))
            {
                startPosition = target.position;
                startRotation = target.rotation;
                dragging = Grab(ray, out grabbed);
            }
        }

        private void Drag(Ray ray)
        {
            if (!Grab(ray, out Vector3 point))
            {
                return;
            }
            if (handle == Handle.Rotate)
            {
                float angle = Vector3.SignedAngle(grabbed - startPosition, point - startPosition, axes[axis]);
                target.rotation = Quaternion.AngleAxis(angle, axes[axis]) * startRotation;
            }
            else
            {
                target.position = startPosition + point - grabbed;
            }
        }

        private bool Grab(Ray ray, out Vector3 point)
        {
            Vector3 normal = axes[axis];
            if (handle == Handle.Move)
            {
                normal = Vector3.Cross(axes[axis], Vector3.Cross(ray.direction, axes[axis]));
            }
            point = default;
            if (normal.sqrMagnitude < 0.0001f || !new Plane(normal, startPosition).Raycast(ray, out float distance))
            {
                return false;
            }
            point = ray.GetPoint(distance);
            if (handle == Handle.Move)
            {
                point = startPosition + Vector3.Project(point - startPosition, axes[axis]);
            }
            return true;
        }

        private void Pick(Camera camera)
        {
            handle = Handle.None;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            float size = Size(camera);
            float best = PickDistance;
            Vector3 mouse = Input.mousePosition;
            for (int i = 0; i < 3; i++)
            {
                Consider(Handle.Move, i, SegmentDistance(camera, mouse, target.position, target.position + axes[i] * size), ref best);
                for (int j = 0; j < RingSegments; j++)
                {
                    Consider(Handle.Rotate, i, SegmentDistance(camera, mouse, RingPoint(i, j, size), RingPoint(i, j + 1, size)), ref best);
                }
            }
            if (handle != Handle.None)
            {
                return;
            }
            Ray ray = camera.ScreenPointToRay(mouse);
            for (int i = 0; i < 3; i++)
            {
                if (!new Plane(axes[i], target.position).Raycast(ray, out float distance))
                {
                    continue;
                }
                Vector3 local = (ray.GetPoint(distance) - target.position) / size;
                float u = local[(i + 1) % 3];
                float v = local[(i + 2) % 3];
                if (u > PlaneStart && u < PlaneEnd && v > PlaneStart && v < PlaneEnd)
                {
                    handle = Handle.Plane;
                    axis = i;
                    return;
                }
            }
        }

        private void Consider(Handle candidate, int index, float distance, ref float best)
        {
            if (distance < best)
            {
                best = distance;
                handle = candidate;
                axis = index;
            }
        }

        private static float SegmentDistance(Camera camera, Vector2 mouse, Vector3 from, Vector3 to)
        {
            Vector3 a = camera.WorldToScreenPoint(from);
            Vector3 b = camera.WorldToScreenPoint(to);
            if (a.z <= 0f || b.z <= 0f)
            {
                return float.MaxValue;
            }
            Vector2 line = (Vector2)b - (Vector2)a;
            float t = line.sqrMagnitude < 0.0001f ? 0f : Mathf.Clamp01(Vector2.Dot(mouse - (Vector2)a, line) / line.sqrMagnitude);
            return Vector2.Distance(mouse, (Vector2)a + line * t);
        }

        private Vector3 RingPoint(int index, int segment, float size)
        {
            float angle = segment * Mathf.PI * 2f / RingSegments;
            Vector3 offset = axes[(index + 1) % 3] * Mathf.Cos(angle) + axes[(index + 2) % 3] * Mathf.Sin(angle);
            return target.position + offset * (size * RingRadius);
        }

        private Color ColorOf(Handle candidate, int index)
        {
            return handle == candidate && axis == index ? selected : colors[index];
        }

        private void OnRenderObject()
        {
            Camera camera = Camera.current;
            if (camera == null || camera != Camera.main)
            {
                return;
            }
            float size = Size(camera);
            material.SetPass(0);
            GL.PushMatrix();
            GL.MultMatrix(Matrix4x4.identity);
            GL.Begin(GL.LINES);
            for (int i = 0; i < 3; i++)
            {
                GL.Color(ColorOf(Handle.Move, i));
                GL.Vertex(target.position);
                GL.Vertex(target.position + axes[i] * size);
                GL.Color(ColorOf(Handle.Rotate, i));
                for (int j = 0; j < RingSegments; j++)
                {
                    GL.Vertex(RingPoint(i, j, size));
                    GL.Vertex(RingPoint(i, j + 1, size));
                }
            }
            GL.End();
            GL.Begin(GL.TRIANGLES);
            for (int i = 0; i < 3; i++)
            {
                Vector3 u = axes[(i + 1) % 3];
                Vector3 v = axes[(i + 2) % 3];
                GL.Color(ColorOf(Handle.Move, i));
                Vector3 bottom = target.position + axes[i] * size;
                Vector3 top = bottom + axes[i] * (size * 0.18f);
                for (int j = 0; j < ConeSegments; j++)
                {
                    GL.Vertex(top);
                    GL.Vertex(bottom + Around(u, v, j) * (size * 0.05f));
                    GL.Vertex(bottom + Around(u, v, j + 1) * (size * 0.05f));
                }
                Color plane = ColorOf(Handle.Plane, i);
                plane.a = 0.45f;
                GL.Color(plane);
                Vector3 a = target.position + (u + v) * (size * PlaneStart);
                Vector3 b = target.position + (u * PlaneEnd + v * PlaneStart) * size;
                Vector3 c = target.position + (u + v) * (size * PlaneEnd);
                Vector3 d = target.position + (u * PlaneStart + v * PlaneEnd) * size;
                GL.Vertex(a);
                GL.Vertex(b);
                GL.Vertex(c);
                GL.Vertex(a);
                GL.Vertex(c);
                GL.Vertex(d);
            }
            GL.End();
            GL.PopMatrix();
        }

        private static Vector3 Around(Vector3 u, Vector3 v, int segment)
        {
            float angle = segment * Mathf.PI * 2f / ConeSegments;
            return u * Mathf.Cos(angle) + v * Mathf.Sin(angle);
        }
    }
}
