using System;

namespace SaturnData.IO.Components;

public class PanelInputComponent : IoComponent
{
    public override IoMessageType MessageType => IoMessageType.PanelInput;
    public override ushort PayloadLength => 4;

    /// <summary>
    /// The current state of the <c>TEST</c> button.
    /// </summary>
    public bool Test { get; set; }

    /// <summary>
    /// The current state of the <c>SERVICE</c> button.
    /// </summary>
    public bool Service { get; set; }

    /// <summary>
    /// The current state of the <c>VOLUME UP</c> button.
    /// </summary>
    public bool VolumeUp { get; set; }

    /// <summary>
    /// The current state of the <c>VOLUME DOWN</c> button.
    /// </summary>
    public bool VolumeDown { get; set; }

    public override byte[] ToBytes() =>
    [
        (byte)MessageType,
        (byte)(PayloadLength & 0xFF),
        (byte)(PayloadLength >> 8),
        (byte)(Test ? 0xFF : 0x00),
        (byte)(Service ? 0xFF : 0x00),
        (byte)(VolumeUp ? 0xFF : 0x00),
        (byte)(VolumeDown ? 0xFF : 0x00),
    ];

    public override void FromBytes(byte[] data)
    {
        try
        {
            Test = data[3] == 0xFF;
            Service = data[4] == 0xFF;
            VolumeUp = data[5] == 0xFF;
            VolumeDown = data[6] == 0xFF;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    public override void Reset()
    {
        Test = false;
        Service = false;
        VolumeUp = false;
        VolumeDown = false;
    }
}