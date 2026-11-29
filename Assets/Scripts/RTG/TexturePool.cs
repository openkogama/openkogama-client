using System;
using UnityEngine;

namespace RTG
{
    public class TexturePool : Singleton<RTG.TexturePool>
    {
        private Texture2D _xAxisLabel;
        private Texture2D _yAxisLabel;
        private Texture2D _zAxisLabel;
        private Texture2D _camPerspMode;
        private Texture2D _camOrthoMode;

        public Texture2D XAxisLabel { get => default; }
        public Texture2D YAxisLabel { get => default; }
        public Texture2D ZAxisLabel { get => default; }
        public Texture2D CamPerspMode { get => default; }
        public Texture2D CamOrthoMode { get => default; }

        public TexturePool() { }
    }
}
