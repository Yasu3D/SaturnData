using System;
using System.Drawing;
using System.Net.Sockets;
using System.Threading.Tasks;
using SaturnData.IO.Messages;

namespace SaturnData.IO;

/// <summary>
/// A basic implementation of a TCP client to connect to the SATURN I/O server. 
/// </summary>
public class IoClient
{
    /// <summary>
    /// The last known state of the <c>Test</c> button, as reported by the <see cref="IoServer"/>.
    /// </summary>
    public bool Test { get; private set; }

    /// <summary>
    /// The last known state of the <c>Service</c> button, as reported by the <see cref="IoServer"/>.
    /// </summary>
    public bool Service { get; private set; }

    /// <summary>
    /// The last known state of the <c>Volume Up</c> button, as reported by the <see cref="IoServer"/>.
    /// </summary>
    public bool VolumeUp { get; private set; }

    /// <summary>
    /// The last known state of the <c>Volume Down</c> button, as reported by the <see cref="IoServer"/>.
    /// </summary>
    public bool VolumeDown { get; private set; }
    
    /// <summary>
    /// The last known state of the input segments, as reported by the <see cref="IoServer"/>.
    /// </summary>
    public bool[,] Segments = new bool[60, 4];

    private TcpClient client = new();
    
    private static NetworkStream? stream = null;
    private static readonly byte[] Buffer = new byte[256];
    
    /// <summary>
    /// Tries to connect to an <see cref="IoServer"/>.
    /// </summary>
    /// <param name="timeoutThreshold">How long to wait for a successful connection, before the attempt times out.</param>
    /// <returns><c>true</c> if the client successfully connects to an <see cref="IoServer"/>.<br/>
    /// <c>false</c> if it times out, or an error occurs.</returns>
    public async Task<bool> TryConnect(float timeoutThreshold)
    {
        return false;
    }
    
    /// <summary>
    /// Reads the <see cref="client">TcpClient</see>'s <see cref="NetworkStream"/> to receive new messages.
    /// </summary>
    /// <remarks>
    /// Needs to be <b>manually called</b> at the desired frequency. (125hz by default)
    /// </remarks>
    public void Receive() { }
    
    /// <summary>
    /// Sends a <see cref="PongMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    public void SendPong() { }
    
    /// <summary>
    /// Sends a <see cref="ReadyMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    public void SendReady() { }

    /// <summary>
    /// Sends a <see cref="ControllerColorMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    /// <param name="colors">The <see cref="Color">Colors</see> to send.</param>
    /// <exception cref="ArgumentException">Thrown when the bounds of <paramref name="colors"/> are not [60, 8].</exception>
    public void SendControllerColor(Color[,] colors)
    {
        if (colors.GetLength(0) != 60 || colors.GetLength(1) != 8)
        {
            throw new ArgumentException("The specified two-dimensional array does not match the bounds [60, 8].");
        }
    }
    
    /// <summary>
    /// Sends a <see cref="PanelColorMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    /// <param name="color">The <see cref="Color"/> to send.</param>
    public void SendPanelColor(Color color) { }
    
    /// <summary>
    /// Sends a <see cref="ReaderColorMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    /// <param name="color">The <see cref="Color"/> to send.</param>
    public void SendReaderColor(Color color) { }
    
    /// <summary>
    /// Cleans up everything network-related.
    /// </summary>
    private void CleanUpNetworkResources()
    {
        client.Close();
        client = new();
        
        stream?.Close();
        stream = null;
    }

    /// <summary>
    /// Resets the I/O state back to its default values. (everything off)
    /// </summary>
    private void ResetState()
    {
        Test = false;
        Service = false;
        VolumeUp = false;
        VolumeDown = false;
        
        Segments = new bool[60, 4];
    }
}