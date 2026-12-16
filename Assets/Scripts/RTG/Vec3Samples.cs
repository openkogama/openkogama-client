using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class Vec3Samples
    {
        private int _maxNumSamples = 2;
        private List<Vector3> _samples = new List<Vector3>();

        public int NumSamples { get => default; }
        public int MaxNumSamples => _maxNumSamples;

        public Vec3Samples() { }

        public void AddSample(Vector3 sample) { }
        public void SetMaxNumSamples(int maxNumSamples) { }
        public Vector3 GetAverage() { return default; }
    }
}
