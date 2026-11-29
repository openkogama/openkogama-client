using System;

internal interface IKogamaInputMap
{
    bool GetBooleanControl(KogamaControls control, KeyState keyState);
}
