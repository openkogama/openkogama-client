using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AvatarFader : MonoBehaviour, IFadeParent
{
    [SerializeField]
    private ShaderFaderInstruction[] normalShaders;
    [SerializeField]
    private ShaderFaderInstruction[] fadeShaders;
    private Transform bodyTransform;
    private Dictionary<string, Shader> normalShadersDictionary;
    private Dictionary<string, Shader> fadeShadersDictionary;
    private string transparencyProperty;
    private string colorProperty;
    private string tintProperty;
    private List<Material> avatarMaterials;
    private bool fading;
    private bool changedShaders;
    private bool prevFading;

    public Transform BodyTransform { get => default; set { } }

    [Serializable]
    public struct ShaderFaderInstruction
    {
        public string originShader;
        public Shader originalShader;
        public Shader replacingShader;
    }

    public AvatarFader() { }

    private void Start() { }
    public void SetTransparency(float fadeFactor) { }
    private Shader GetShader(Shader currShader, bool fading) { return default; }
    public void AddFadeMaterial(Material addRenderer) { }
    public void RemoveFadeMaterial(Material removeMaterial) { }
}
