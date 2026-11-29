using System;
using UnityEngine;

public class Fader : MonoBehaviour
{
    private Renderer _renderer;
    private Shader normalShader;
    public Shader fadeShader;
    private bool faded;

    public Fader() { }

    public void Awake() { }
    public void Fade(float fadeFactor) { }
}
