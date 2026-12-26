using System.Net.Sockets;

namespace SaturnData.IO;

/// <summary>
/// Differentiates between I/O messages that the <see cref="IoServer"/> and <see cref="IoClient"/> send to each other.
/// </summary>
/// <remarks>
/// The most significant bit indicates the sender.<br/>
/// <c>0b1_______</c> = <see cref="IoServer"/><br/>
/// <c>0b0_______</c> = <see cref="IoClient"/>
/// </remarks>
public enum IoMessageType : byte
{
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Initial connection message.
    /// </summary>
    Ping = 0b_0111_0000,
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Initial connection message.
    /// </summary>
    Pong = 0b_1111_0000,
    
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// The client has disconnected from the server.
    /// </summary>
    ClientDisconnected = 0b_0111_0001,
    /// <summary>
    /// From: Server (External Software)<br/>
    /// The server has disconnected the client.
    /// </summary>
    ServerDisconnected = 0b_1111_0001,
    
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Request to initialize hardware.
    /// </summary>
    Initialize = 0b_0111_0010,
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Hardware initialization is complete, ready to receive data.
    /// </summary>
    Ready      = 0b_1111_0010,
    
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Updates the LED colors of the controller.
    /// </summary>
    ControllerColor = 0b_0111_0011,
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Reports the input state of the controller.
    /// </summary>
    ControllerInput = 0b_1111_0011,
    
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Updates the LED colors of the I/O panel.
    /// </summary>
    PanelColor = 0b_0111_0100,
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Reports the input state of the I/O panel buttons.
    /// </summary>
    PanelInput = 0b_1111_0100,
    
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Updates the LED colors of the card reader.
    /// </summary>
    ReaderColor = 0b_0111_0101,
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Reports a card reader scan.
    /// </summary>
    ReaderInput = 0b_1111_0101,
}

/// <summary>
/// Represents a part of the SATURN Input and Output systems.
/// </summary>
public abstract class IoComponent
{
    /// <summary>
    /// The type of I/O message that represents the state of this <see cref="IoComponent"/>.
    /// </summary>
    public abstract IoMessageType MessageType { get; }

    /// <summary>
    /// The length of the payload, once the component's state has been serialized.
    /// </summary>
    public abstract ushort PayloadLength { get; }
    
    /// <summary>
    /// Serializes the state of this <see cref="IoComponent"/> as bytes to send through the Server and Client <see cref="Socket">Sockets</see>
    /// </summary>
    /// <returns>An array of bytes representing the state of the <see cref="IoComponent"/>.</returns>
    public abstract byte[] ToBytes();
    
    /// <summary>
    /// Deserializes and applies data to the state of this <see cref="IoComponent"/>. 
    /// </summary>
    /// <param name="data">The data to deserialize and apply.</param>
    public abstract void FromBytes(byte[] data);

    /// <summary>
    /// Resets the component to its default state.
    /// </summary>
    public abstract void Reset();
}