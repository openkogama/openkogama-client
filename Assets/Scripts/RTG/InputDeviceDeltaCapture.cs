using System;
using UnityEngine;

namespace RTG
{
    public class InputDeviceDeltaCapture
    {
        private int _id;
        private Vector3 _origin;
        private Vector3 _delta;

        public int Id { get => default; }
        public Vector3 Origin { get => default; }
        public Vector3 Delta { get => default; }

        public InputDeviceDeltaCapture(int id, Vector3 origin) { }

        public void Update(Vector3 devicePosition) { }
    }
}
