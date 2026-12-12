using System;

namespace SaturnData.IO.Components;

public class ControllerInputComponent : IoComponent
{
    public override IoMessageType MessageType => IoMessageType.ControllerInput;
    public override ushort PayloadLength => 240;
    
    /// <summary>
    /// The current input state of all segments on the Controller.
    /// </summary>
    public readonly bool[,] Inputs = new bool[60, 4];
    
    public override byte[] ToBytes()
    {
        byte[] data = new byte[PayloadLength + 3];

        data[0] = (byte)MessageType;
        data[1] = (byte)(PayloadLength & 0xFF);
        data[2] = (byte)(PayloadLength >> 8);

        for (int x = 0; x < 60; x++)
        for (int y = 0; y < 4; y++)
        {
            data[3 + x * 4 + y] = (byte)(Inputs[x, y] ? 0xFF : 0x00);
        }

        return data;
    }

    public override void FromBytes(byte[] data)
    {
        try
        {
            for (int x = 0; x < 60; x++)
            for (int y = 0; y < 4; y++)
            {
                Inputs[x, y] = data[3 + x * 4 + y] == 0xFF;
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
        for (int y = 0; y < 4; y++)
        {
            Inputs[x, y] = false;
        }
    }
}