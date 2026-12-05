using System.Drawing;
using System.Runtime.InteropServices;

namespace SaturnData.IO.Messages;

/// <summary>
/// Represents the color data that is sent to card reader LEDs.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ReaderColorMessage
{
    public ReaderColorMessage(Color readerColor)
    {
        IoMessageType = IoMessageType.ReaderColor;
        Length = 3;

        LedData = new byte[3];

        LedData[0] = readerColor.R;
        LedData[1] = readerColor.G;
        LedData[2] = readerColor.B;
    }

    /// <summary>
    /// The identifier byte for this type of I/O message.
    /// </summary>
    [MarshalAs(UnmanagedType.U1)]
    public IoMessageType IoMessageType;

    /// <summary>
    /// The number of bytes the message payload contains.
    /// </summary>
    public ushort Length;

    /// <summary>
    /// The current colors of the card reader.<br/>
    /// Each color is 3 bytes; ordered R-G-B.
    /// </summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
    public byte[] LedData;
}