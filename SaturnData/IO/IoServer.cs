using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using SaturnData.IO.Messages;

namespace SaturnData.IO;

/// <summary>
/// A basic implementation of a TCP server to connect to the SATURN I/O client. 
/// </summary>
public class IoServer
{
    /// <summary>
    /// The colors of the controller LED array.
    /// </summary>
    public Color[,] ControllerColors { get; private set; } = new Color[60,8];

    /// <summary>
    /// The color of the panel LEDs.
    /// </summary>
    public Color PanelColor { get; private set; } = new();
    
    /// <summary>
    /// The color of the card reader LEDs.
    /// </summary>
    public Color ReaderColor { get; private set; } = new();

    public static readonly IPAddress Address = IPAddress.Loopback;
    public static readonly int Port = 7876;

    private readonly TcpListener listener = new(Address, Port);
    private TcpClient? client = null;

    private static NetworkStream? stream = null;
    private static readonly byte[] Buffer = new byte[256]; // TODO: make larger for ControllerColorMessage, or keep size small and read data sequentially?

    /// <summary>
    /// Starts the I/O server.
    /// </summary>
    public void Start()
    {
        listener.Start();
    }

    /// <summary>
    /// Shuts down the I/O server.
    /// </summary>
    public void Shutdown() { }
    
    /// <summary>
    /// Searches for a client.
    /// </summary>
    public void SearchForClient() { }

    /// <summary>
    /// Reads the <see cref="client">TcpClient</see>'s <see cref="NetworkStream"/> to receive new messages.
    /// </summary>
    /// <remarks>
    /// Needs to be <b>manually called</b> at the desired frequency. (60hz by default)
    /// </remarks>
    public void Receive() { }

    /// <summary>
    /// Sends a <see cref="PingMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    public void SendPing() { }
    
    /// <summary>
    /// Sends an <see cref="InitializeMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    public void SendInitialize() { }
    
    /// <summary>
    /// Sends a <see cref="ControllerInputMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    /// <param name="segments">The state of the controller segments.</param>
    /// <exception cref="ArgumentException">Thrown when the bounds of <paramref name="segments"/> are not [60, 4].</exception>
    public void SendControllerInput(bool[,] segments)
    {
        if (segments.GetLength(0) != 60 || segments.GetLength(1) != 4)
        {
            throw new ArgumentException("The specified two-dimensional array does not match the bounds [60, 4].");
        }
    }

    /// <summary>
    /// Sends a <see cref="PanelInputMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    /// <param name="test">The state of the <c>Test</c> button.</param>
    /// <param name="service">The state of the <c>Service</c> button.</param>
    /// <param name="volumeUp">The state of the <c>Volume Up</c> button.</param>
    /// <param name="volumeDown">The state of the <c>Volume Down</c> button.</param>
    public void SendPanelInput(bool test, bool service, bool volumeUp, bool volumeDown) { }
    
    /// <summary>
    /// Sends a <see cref="ReaderInputMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    /// <param name="success">Was the card scanned successfully?</param>
    /// <param name="id">The Id of the scanned card. Can be <see cref="String.Empty"/> if <paramref name="success"/> is <c>false</c>.</param>
    public void SendReaderInput(bool success, string id) { }

    /// <summary>
    /// Cleans up everything network-related.
    /// </summary>
    private void CleanUpNetworkResources()
    {
        client?.Close();
        client = null;
        
        stream?.Close();
        stream = null;
    }

    /// <summary>
    /// Resets the I/O state back to its default values.
    /// </summary>
    private void ResetState()
    {
        ControllerColors = new Color[60, 8];
        PanelColor = new();
        ReaderColor = new();
    }
}