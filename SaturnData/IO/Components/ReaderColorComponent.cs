using System;
using System.Drawing;

namespace SaturnData.IO.Components;

public class ReaderColorComponent : IoComponent
{
    public override IoMessageType MessageType => IoMessageType.ReaderColor;
    public override ushort PayloadLength => 3;
    
    /// <summary>
    /// The color of the card reader LEDs.
    /// </summary>
    public Color Color { get; set; }
    
    public override byte[] ToBytes() => [ (byte)MessageType, (byte)(PayloadLength & 0xFF), (byte)(PayloadLength >> 8), Color.R, Color.G, Color.B ];

    public override void FromBytes(byte[] data)
    {
        try
        {
            Color = Color.FromArgb(data[3], data[4], data[5]);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    public override void Reset()
    {
        Color = Color.FromArgb(0, 0, 0);
    }
}