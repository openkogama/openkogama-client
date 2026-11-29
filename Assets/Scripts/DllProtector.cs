using System;
using System.Collections.Generic;
using MV.WorldObject.AntiCheat;

public static class DllProtector
{
    private static extern uint GetCrcData(byte[] buffer, int len);
    private static int FirstIndexOf(byte[] data, int startIndex, byte val) { return default; }
    public static List<FileData> GetCRCData() { return default; }
    private static List<FileData> ParseCrcData(byte[] crcData, uint numOfWrittenBytes) { return default; }
}
