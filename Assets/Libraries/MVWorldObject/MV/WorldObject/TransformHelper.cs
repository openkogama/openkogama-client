using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;
using UnityEngine;

namespace MV.WorldObject
{
    public static class TransformHelper
    {
        public static Vector3 GetPosition(Dictionary<byte, object> positionData)
        {
            return new Vector3(MVMath.TryValidateFloat((float)positionData[(byte)MVParameterKeys.PosX]), MVMath.TryValidateFloat((float)positionData[(byte)MVParameterKeys.PosY]), MVMath.TryValidateFloat((float)positionData[(byte)MVParameterKeys.PosZ]));
        }

        public static Quaternion GetRotation(Dictionary<byte, object> rotationData)
        {
            return new Quaternion(MVMath.TryValidateFloat((float)rotationData[(byte)MVParameterKeys.RotX]), MVMath.TryValidateFloat((float)rotationData[(byte)MVParameterKeys.RotY]), MVMath.TryValidateFloat((float)rotationData[(byte)MVParameterKeys.RotZ]), MVMath.TryValidateFloat((float)rotationData[(byte)MVParameterKeys.RotW]));
        }

        public static void SetPosition(Vector3 position, Dictionary<byte, object> data)
        {
            data.Add((byte)MVParameterKeys.PosX, MVMath.TryValidateFloat(position.x));
            data.Add((byte)MVParameterKeys.PosY, MVMath.TryValidateFloat(position.y));
            data.Add((byte)MVParameterKeys.PosZ, MVMath.TryValidateFloat(position.z));
        }

        public static void SetRotation(Quaternion rotation, Dictionary<byte, object> data)
        {
            data.Add((byte)MVParameterKeys.RotX, MVMath.TryValidateFloat(rotation.x));
            data.Add((byte)MVParameterKeys.RotY, MVMath.TryValidateFloat(rotation.y));
            data.Add((byte)MVParameterKeys.RotZ, MVMath.TryValidateFloat(rotation.z));
            data.Add((byte)MVParameterKeys.RotW, MVMath.TryValidateFloat(rotation.w));
        }

        public static void SetScale(Vector3 scale, Dictionary<byte, object> data)
        {
            data.Add((byte)MVParameterKeys.ScaleX, MVMath.TryValidateFloat(scale.x));
            data.Add((byte)MVParameterKeys.ScaleY, MVMath.TryValidateFloat(scale.y));
            data.Add((byte)MVParameterKeys.ScaleZ, MVMath.TryValidateFloat(scale.z));
        }
    }
}
