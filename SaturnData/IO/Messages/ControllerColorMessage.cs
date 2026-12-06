using System.Drawing;
using System.Runtime.InteropServices;

namespace SaturnData.IO.Messages;

// TODO: index math for controller might be wrong
/// <summary>
/// Represents the color data that is sent to SATURN Controller LEDs.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ControllerColorMessage
{
    public ControllerColorMessage(Color[,] data)
    {
        IoMessageId = IoMessageType.ControllerColor;
        Length = 1440;

        LedColors = new byte[1440];
        for (int x = 0; x < 60; x++)
        for (int y = 0; y < 8; y++)
        {
            Color color = data[x, y];

            int i = (x * 8 + y) * 3;
            LedColors[i + 0] = color.R;
            LedColors[i + 1] = color.G;
            LedColors[i + 2] = color.B;
        }
    }

    /// <summary>
    /// The identifier byte for this type of I/O message.
    /// </summary>
    [MarshalAs(UnmanagedType.U1)]
    public IoMessageType IoMessageId;

    /// <summary>
    /// The number of bytes the message payload contains.
    /// </summary>
    public ushort Length;

    /// <summary>
    /// The current color of all segments.<br/>
    /// Each color is 3 bytes; ordered R-G-B.
    /// </summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1440)]
    public byte[] LedColors;
}