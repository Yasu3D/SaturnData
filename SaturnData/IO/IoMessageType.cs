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
    Ping = 0b_00000000,
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Initial connection message.
    /// </summary>
    Pong = 0b_10000000,
    
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Request to initialize hardware.
    /// </summary>
    Initialize = 0b_00000001,
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Hardware initialization is complete, ready to receive data.
    /// </summary>
    Ready      = 0b_10000001,
    
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Updates the LED colors of the controller.
    /// </summary>
    ControllerColor = 0b_00000010,
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Reports the input state of the controller.
    /// </summary>
    ControllerInput = 0b_10000010,
    
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Updates the LED colors of the I/O panel.
    /// </summary>
    PanelColor = 0b_00000011,
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Reports the input state of the I/O panel buttons.
    /// </summary>
    PanelInput = 0b_10000011,
    
    /// <summary>
    /// From: Server (External Software)<br/>
    /// Updates the LED colors of the card reader.
    /// </summary>
    ReaderColor = 0b_00000100,
    /// <summary>
    /// From: Client (SATURN)<br/>
    /// Reports a card reader scan.
    /// </summary>
    ReaderInput = 0b_10000100,
}