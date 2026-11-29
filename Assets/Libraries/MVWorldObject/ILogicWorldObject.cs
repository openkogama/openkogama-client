using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public interface ILogicWorldObject
{
    IInputSignalReceiver InputSignalReceiver { get; }
}
