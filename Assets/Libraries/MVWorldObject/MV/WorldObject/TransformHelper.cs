using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public static class TransformHelper
    {
        public static Vector3 GetPosition(Dictionary<byte, object> positionData)
        {
            return new Vector3(MVMath.TryValidateFloat((float)positionData[24]), MVMath.TryValidateFloat((float)positionData[25]), MVMath.TryValidateFloat((float)positionData[26]));
        }

        public static Quaternion GetRotation(Dictionary<byte, object> rotationData)
        {
            return new Quaternion(MVMath.TryValidateFloat((float)rotationData[27]), MVMath.TryValidateFloat((float)rotationData[28]), MVMath.TryValidateFloat((float)rotationData[29]), MVMath.TryValidateFloat((float)rotationData[30]));
        }

        public static void SetPosition(Vector3 position, Dictionary<byte, object> data)
        {
            data.Add(24, MVMath.TryValidateFloat(position.x));
            data.Add(25, MVMath.TryValidateFloat(position.y));
            data.Add(26, MVMath.TryValidateFloat(position.z));
        }

        public static void SetRotation(Quaternion rotation, Dictionary<byte, object> data)
        {
            data.Add(27, MVMath.TryValidateFloat(rotation.x));
            data.Add(28, MVMath.TryValidateFloat(rotation.y));
            data.Add(29, MVMath.TryValidateFloat(rotation.z));
            data.Add(30, MVMath.TryValidateFloat(rotation.w));
        }

        public static void SetScale(Vector3 scale, Dictionary<byte, object> data)
        {
            data.Add(31, MVMath.TryValidateFloat(scale.x));
            data.Add(32, MVMath.TryValidateFloat(scale.y));
            data.Add(33, MVMath.TryValidateFloat(scale.z));
        }
    }
}
