using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ExitGames.Client.Photon
{
    public delegate object DeserializeStreamMethod(StreamBuffer inStream, short length);
}
