using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed unsafe class ScriptsRenderer
{
    private const MeshUpdateFlags Quiet = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
    private static readonly int mainTexture = Shader.PropertyToID("_MainTex");
    private static readonly int testMode = Shader.PropertyToID("unity_GUIZTestMode");
    private static readonly VertexAttributeDescriptor[] layout =
    {
        new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 2),
        new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
        new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2)
    };

    private sealed class Picture
    {
        public Texture2D smooth;
        public Texture2D sharp;
    }

    private struct Draw
    {
        public Rect clip;
        public ulong texture;
        public bool nearest;
    }

    private readonly Dictionary<ulong, Picture> pictures = new Dictionary<ulong, Picture>();
    private readonly List<Draw> draws = new List<Draw>();
    private readonly List<SubMeshDescriptor> parts = new List<SubMeshDescriptor>();
    private readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
    private CommandBuffer commands;
    private Material material;
    private Mesh mesh;
    private Vector2 size;

    public void Load(in ScriptsNative.Output output)
    {
        for (int i = 0; i < output.textureCount; i++)
        {
            Apply(output.textures[i]);
        }
        draws.Clear();
        parts.Clear();
        size = new Vector2(output.width, output.height);
        if (output.commandCount == 0)
        {
            return;
        }
        if (mesh == null)
        {
            mesh = new Mesh { name = "scripts", hideFlags = HideFlags.HideAndDontSave };
            mesh.MarkDynamic();
        }
        mesh.SetVertexBufferParams(output.vertexCount, layout);
        mesh.SetIndexBufferParams(output.indexCount, IndexFormat.UInt32);
        NativeArray<ScriptsNative.Vertex> vertices = Copy(output.vertices, output.vertexCount);
        mesh.SetVertexBufferData(vertices, 0, 0, vertices.Length, 0, Quiet);
        vertices.Dispose();
        NativeArray<uint> indices = Copy(output.indices, output.indexCount);
        mesh.SetIndexBufferData(indices, 0, 0, indices.Length, Quiet);
        indices.Dispose();
        for (int i = 0; i < output.commandCount; i++)
        {
            ScriptsNative.Command command = output.commands[i];
            draws.Add(new Draw
            {
                clip = Rect.MinMaxRect(command.left, command.top, command.right, command.bottom),
                texture = command.texture,
                nearest = command.nearest != 0
            });
            parts.Add(new SubMeshDescriptor(command.first, command.count) { firstVertex = 0, vertexCount = output.vertexCount });
        }
        mesh.SetSubMeshes(parts, Quiet);
    }

    public void Paint()
    {
        if (draws.Count == 0 || size.x <= 0f || size.y <= 0f)
        {
            return;
        }
        if (material == null)
        {
            material = new Material(Canvas.GetDefaultCanvasMaterial()) { name = "scripts", hideFlags = HideFlags.HideAndDontSave };
        }
        if (commands == null)
        {
            commands = new CommandBuffer { name = "scripts" };
        }
        float scaleX = Screen.width / size.x;
        float scaleY = Screen.height / size.y;
        commands.Clear();
        commands.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
        commands.SetViewport(new Rect(0f, 0f, Screen.width, Screen.height));
        commands.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.Ortho(0f, size.x, size.y, 0f, -1f, 1f));
        commands.SetGlobalFloat(testMode, (float)CompareFunction.Always);
        for (int i = 0; i < draws.Count; i++)
        {
            Draw draw = draws[i];
            Texture texture = Find(draw.texture, draw.nearest);
            float left = Mathf.Max(0f, draw.clip.xMin * scaleX);
            float right = Mathf.Min(Screen.width, draw.clip.xMax * scaleX);
            float top = Mathf.Max(0f, draw.clip.yMin * scaleY);
            float bottom = Mathf.Min(Screen.height, draw.clip.yMax * scaleY);
            if (texture == null || right <= left || bottom <= top)
            {
                continue;
            }
            block.SetTexture(mainTexture, texture);
            commands.EnableScissorRect(new Rect(left, Screen.height - bottom, right - left, bottom - top));
            commands.DrawMesh(mesh, Matrix4x4.identity, material, i, 0, block);
        }
        commands.DisableScissorRect();
        Graphics.ExecuteCommandBuffer(commands);
    }

    public void Release()
    {
        foreach (Picture picture in pictures.Values)
        {
            Destroy(picture);
        }
        pictures.Clear();
        draws.Clear();
        UnityEngine.Object.Destroy(mesh);
        UnityEngine.Object.Destroy(material);
        commands?.Release();
        commands = null;
    }

    private static NativeArray<T> Copy<T>(T* data, int count) where T : unmanaged
    {
        NativeArray<T> array = new NativeArray<T>(count, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        UnsafeUtility.MemCpy(array.GetUnsafePtr(), data, (long)count * sizeof(T));
        return array;
    }

    private Texture Find(ulong id, bool nearest)
    {
        if (!pictures.TryGetValue(id, out Picture picture))
        {
            return null;
        }
        if (!nearest)
        {
            return picture.smooth;
        }
        if (picture.sharp == null)
        {
            picture.sharp = Create(picture.smooth.width, picture.smooth.height, FilterMode.Point);
            picture.sharp.LoadRawTextureData(picture.smooth.GetRawTextureData<byte>());
            picture.sharp.Apply(updateMipmaps: false, makeNoLongerReadable: false);
        }
        return picture.sharp;
    }

    private void Apply(ScriptsNative.TextureOp op)
    {
        switch (op.kind)
        {
            case 0:
            {
                Picture picture = new Picture { smooth = Create(op.width, op.height, FilterMode.Bilinear) };
                picture.smooth.LoadRawTextureData((IntPtr)op.pixels, op.width * op.height * 4);
                picture.smooth.Apply(updateMipmaps: false, makeNoLongerReadable: false);
                pictures[op.id] = picture;
                break;
            }
            case 1:
            {
                if (!pictures.TryGetValue(op.id, out Picture picture))
                {
                    break;
                }
                Patch(picture.smooth, op);
                if (picture.sharp != null)
                {
                    Patch(picture.sharp, op);
                }
                break;
            }
            case 2:
            {
                if (pictures.TryGetValue(op.id, out Picture picture))
                {
                    Destroy(picture);
                    pictures.Remove(op.id);
                }
                break;
            }
        }
    }

    private static void Patch(Texture2D texture, ScriptsNative.TextureOp op)
    {
        NativeArray<byte> pixels = texture.GetRawTextureData<byte>();
        byte* target = (byte*)pixels.GetUnsafePtr();
        for (int row = 0; row < op.height; row++)
        {
            UnsafeUtility.MemCpy(target + ((long)(op.y + row) * texture.width + op.x) * 4, op.pixels + (long)row * op.width * 4, op.width * 4);
        }
        texture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
    }

    private static Texture2D Create(int width, int height, FilterMode filter)
    {
        return new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false)
        {
            filterMode = filter,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
    }

    private static void Destroy(Picture picture)
    {
        UnityEngine.Object.Destroy(picture.smooth);
        UnityEngine.Object.Destroy(picture.sharp);
    }
}
