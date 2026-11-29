using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class Vec3Samples
    {
        private int _maxNumSamples;
        private List<Vector3> _samples;

        public int NumSamples { get => default; }
        public int MaxNumSamples { get => default; }

        public Vec3Samples() { }

        public void AddSample(Vector3 sample) { }
        public void SetMaxNumSamples(int maxNumSamples) { }
        public Vector3 GetAverage() { return default; }
    }
}
