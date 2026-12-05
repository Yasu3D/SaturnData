using System.Runtime.InteropServices;

namespace SaturnData.IO.Messages;

/// <summary>
/// Represents the card data that is received from a card reader.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ReaderInputMessage
{
    public ReaderInputMessage(bool success, string id)
    {
        IoMessageType = IoMessageType.ReaderInput;
        Length = (ushort)(id.Length + 1);

        Success = success;
        Id = id;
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
    /// Was the scan successful?
    /// </summary>
    public bool Success;

    /// <summary>
    /// The scanned Id reported by the card reader, as an ASCII string.
    /// </summary>
    public string Id;
}