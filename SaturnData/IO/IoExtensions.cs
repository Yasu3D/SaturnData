using System;
using System.Runtime.InteropServices;

namespace SaturnData.IO;

public static class IoExtensions
{
    public static byte[] ToBytes<T>(this T structure) where T : struct
    {
        int size = Marshal.SizeOf(structure);
        byte[] bytes = new byte[size];

        IntPtr ptr = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(structure, ptr, true);
            Marshal.Copy(ptr, bytes, 0, size);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }

        return bytes;
    }
}