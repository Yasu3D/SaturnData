using System.Runtime.InteropServices;

namespace SaturnData.IO.Messages;

// TODO: index math for controller might be wrong
/// <summary>
/// Represents the player input data that is received from a SATURN Controller.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ControllerInputMessage
{
    public ControllerInputMessage(bool[,] segments)
    {
        IoMessageType = IoMessageType.ControllerInput;
        Length = 240;

        Segments = new bool[240];
        for (int x = 0; x < 60; x++)
        for (int y = 0; y < 4; y++)
        {
            Segments[x * 4 + y] = segments[x, y];
        }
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
    /// The current state of all segments.<br/>
    /// <c>true</c> = Pressed.<br/>
    /// <c>false</c> = Unpressed.<br/>
    /// </summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 240)]
    public bool[] Segments;
}