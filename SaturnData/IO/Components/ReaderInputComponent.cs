using System;
using System.Text;

namespace SaturnData.IO.Components;

public class ReaderInputComponent : IoComponent
{
    public override IoMessageType MessageType => IoMessageType.ReaderInput;
    public override ushort PayloadLength => (ushort)(CardId.Length + 1);

    /// <summary>
    /// Invoked when a card is scanned.
    /// </summary>
    public event EventHandler<(bool, string)>? CardScanned;

    /// <summary>
    /// Was the last card scan successful?
    /// </summary>
    public bool Success { get; set; } = false;
    
    /// <summary>
    /// The Id of the last scanned card.
    /// </summary>
    public string CardId { get; set; } = "";

    public override byte[] ToBytes() =>
    [
        (byte)MessageType,
        (byte)(PayloadLength & 0xFF),
        (byte)(PayloadLength >> 8),
        (byte)(Success ? 0xFF : 0x00),
        .. Encoding.ASCII.GetBytes(CardId),
    ];

    public override void FromBytes(byte[] data)
    {
        try
        {
            Success = data[3] == 0xFF;
            CardId = Encoding.ASCII.GetString(data[4..]);
            
            CardScanned?.Invoke(this, (Success, CardId));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    public override void Reset()
    {
        Success = false;
        CardId = "";
    }
}