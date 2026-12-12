using System;
using System.Drawing;

namespace SaturnData.IO.Components;

public class ControllerColorComponent : IoComponent
{
    public override IoMessageType MessageType => IoMessageType.ControllerColor;
    public override ushort PayloadLength => 1440;
    
    /// <summary>
    /// The current colors of all segments on the Controller.
    /// </summary>
    public readonly Color[,] Colors = new Color[60, 8];
    
    public override byte[] ToBytes()
    {
        byte[] data = new byte[PayloadLength + 3];

        data[0] = (byte)MessageType;
        data[1] = (byte)(PayloadLength & 0xFF);
        data[2] = (byte)(PayloadLength >> 8);

        for (int x = 0; x < 60; x++)
        for (int y = 0; y < 8; y++)
        {
            Color color = Colors[x, y];

            int i = (x * 8 + y) * 3;
            data[3 + i + 0] = color.R;
            data[3 + i + 1] = color.G;
            data[3 + i + 2] = color.B;
        }

        return data;
    }

    public override void FromBytes(byte[] data)
    {
        try
        {
            for (int x = 0; x < 60; x++)
            for (int y = 0; y < 8; y++)
            {
                int i = (x * 8 + y) * 3;
                byte r = data[3 + i + 0];
                byte g = data[3 + i + 1];
                byte b = data[3 + i + 2];

                Colors[x, y] = Color.FromArgb(r, g, b);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    public override void Reset()
    {
        for (int x = 0; x < 60; x++)
        for (int y = 0; y < 8; y++)
        {
            Colors[x, y] = Color.FromArgb(0, 0, 0);
        }
    }
}