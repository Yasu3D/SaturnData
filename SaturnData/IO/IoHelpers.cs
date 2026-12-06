using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace SaturnData.IO;

public static class IoHelpers
{
    public static async Task ReadAsyncExactly(this Stream stream, byte[] buffer, int offset, int count)
    {
        int bytesRead = 0;
        while (bytesRead < count)
        {
            bytesRead += await stream.ReadAsync(buffer, offset + bytesRead, count - bytesRead);
        }
    }
    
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