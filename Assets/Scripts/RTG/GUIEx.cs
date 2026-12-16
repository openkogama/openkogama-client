using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class GUIEx
    {
        private static Stack<Color> _colorStack = new Stack<Color>();

        static GUIEx() { }

        public static void PushColor(Color color) { }
        public static void PopColor() { }
    }
}
