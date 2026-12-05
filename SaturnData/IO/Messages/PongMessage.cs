using System.Runtime.InteropServices;

namespace SaturnData.IO.Messages;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct PongMessage
{
    public PongMessage()
    {
        IoMessageType = IoMessageType.Pong;
        Length = 0;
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
}