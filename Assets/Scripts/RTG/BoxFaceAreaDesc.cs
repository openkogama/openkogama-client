using System;

namespace RTG
{
    public struct BoxFaceAreaDesc
    {
        public BoxFaceAreaType AreaType;
        public float Area;

        public BoxFaceAreaDesc(BoxFaceAreaType areaType, float area) : this() { }

        public static BoxFaceAreaDesc GetInvalid() { return default; }
    }
}
