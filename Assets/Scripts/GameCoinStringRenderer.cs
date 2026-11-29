using System;
using System.Collections.Generic;
using UnityEngine;

public class GameCoinStringRenderer : MonoBehaviour
{
    [SerializeField]
    private Material stringMaterial;
    private Queue<PriceTagString> strings;

    private struct PriceTagString
    {
        public Vector3 start;
        public Vector3 end;
        public Color color;
    }

    public GameCoinStringRenderer() { }

    public void Start() { }
    public void AddString(Vector3 start, Vector3 end, Color color) { }
    private void OnPostRender() { }
    private void DrawString(PriceTagString s) { }
}
