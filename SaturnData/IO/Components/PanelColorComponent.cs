using System;
using System.Drawing;

namespace SaturnData.IO.Components;

public class PanelColorComponent : IoComponent
{
    public override IoMessageType MessageType => IoMessageType.PanelColor;
    public override ushort PayloadLength => 3;
    
    /// <summary>
    /// The color of the front panel LEDs.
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