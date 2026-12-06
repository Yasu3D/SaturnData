using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using SaturnData.IO.Messages;

namespace SaturnData.IO;

// TODO: index math for controller might be wrong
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

    private bool isRunning = false;
    private bool isAcceptingClient = false;
    private bool isReceivingData;
    
    private readonly TcpListener listener = new(Address, Port);
    private TcpClient? client = null;

    private static NetworkStream? stream = null;
    private static readonly byte[] Buffer = new byte[2048];

    /// <summary>
    /// Starts the I/O server.
    /// </summary>
    public async void Start()
    {
        listener.Start();
        isRunning = true;

        while (isRunning)
        {
            await SearchForClient();
            await Task.Delay(10);
        }
    }

    /// <summary>
    /// Stops the I/O server.
    /// </summary>
    public void Stop()
    {
        isRunning = false;
        listener.Stop();
        
        CleanUpNetworkResources();
        ResetState();
    }

    /// <summary>
    /// Searches for a client.
    /// </summary>
    public async Task SearchForClient()
    {
        if (client != null) return;
        if (isAcceptingClient) return;
        if (!listener.Pending()) return;

        isAcceptingClient = true;
        
        TcpClient? newClient = null;
        NetworkStream? newStream = null;
        
        try
        {
            CleanUpNetworkResources();

            newClient = await listener.AcceptTcpClientAsync();
            newStream = newClient.GetStream();

            byte[] buffer = new byte[Buffer.Length];
            newClient.SendBufferSize = Buffer.Length;
            newClient.ReceiveBufferSize = Buffer.Length;

            // Ping
            await newStream.ReadAsyncExactly(buffer, 0, 3);
            IoMessageType messageType = (IoMessageType)buffer[0];

            if (messageType != IoMessageType.Ping)
            {
                throw new();
            }

            // Pong
            byte[] data = new PongMessage().ToBytes();
            await newStream.WriteAsync(data, 0, data.Length);

            // Initialize
            await newStream.ReadAsyncExactly(buffer, 0, 3);
            messageType = (IoMessageType)buffer[0];

            if (messageType != IoMessageType.Initialize)
            {
                isAcceptingClient = false;
                return;
            }

            bool initSuccessful = await Initialize();
            if (!initSuccessful)
            {
                throw new();
            }

            // Ready
            data = new ReadyMessage().ToBytes();
            await newStream.WriteAsync(data, 0, data.Length);

            client = newClient;
            stream = newStream;

            isAcceptingClient = false;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            
            newStream?.Close();
            newClient?.Close();
        }
        
        isAcceptingClient = false;
    }

    
    /// <summary>
    /// Writes the specified data to the <see cref="client">TcpClient</see>'s <see cref="NetworkStream"/>.
    /// </summary>
    /// <param name="data">The data to write.</param>
    public async void Send(byte[] data)
    {
        if (client == null || !client.Connected) return;
        if (stream == null) return;

        try
        {
            await stream.WriteAsync(data, 0, data.Length);
        }
        catch (Exception ex)
        {
            // Handled.
            Console.WriteLine(ex);
        }
    }
    
    /// <summary>
    /// Reads the <see cref="client">TcpClient</see>'s <see cref="NetworkStream"/> to receive new messages.
    /// </summary>
    /// <remarks>
    /// Needs to be <b>manually called</b> at the desired frequency.
    /// </remarks>
    public async void Receive()
    {
        if (isReceivingData) return;
        if (client == null || !client.Connected) return;
        if (stream == null || !stream.DataAvailable) return;
        
        isReceivingData = true;
        
        try
        {
            await stream.ReadAsyncExactly(Buffer, 0, 1);
            IoMessageType messageType = (IoMessageType)Buffer[0];
            
            if (messageType == IoMessageType.ControllerColor)
            {
                await stream.ReadAsyncExactly(Buffer, 0, 2);
                ushort messageLength = BitConverter.ToUInt16(Buffer, 0);

                await stream.ReadAsyncExactly(Buffer, 0, messageLength);

                for (int x = 0; x < 60; x++)
                for (int y = 0; y < 8; y++)
                {
                    int i = (x * 8 + y) * 3;
                    byte r = Buffer[i];
                    byte g = Buffer[i + 1];
                    byte b = Buffer[i + 2];

                    ControllerColors[x, y] = Color.FromArgb(0, r, g, b);
                }
            }

            else if (messageType == IoMessageType.PanelColor)
            {
                await stream.ReadAsyncExactly(Buffer, 0, 2);
                ushort messageLength = BitConverter.ToUInt16(Buffer, 0);

                await stream.ReadAsyncExactly(Buffer, 0, messageLength);
                
                byte r = Buffer[0];
                byte g = Buffer[1];
                byte b = Buffer[2];

                PanelColor = Color.FromArgb(0, r, g, b);
            }

            else if (messageType == IoMessageType.ReaderColor)
            {
                await stream.ReadAsyncExactly(Buffer, 0, 2);
                ushort messageLength = BitConverter.ToUInt16(Buffer, 0);

                await stream.ReadAsyncExactly(Buffer, 0, messageLength);
                
                byte r = Buffer[0];
                byte g = Buffer[1];
                byte b = Buffer[2];

                ReaderColor = Color.FromArgb(0, r, g, b);
            }
        }
        catch (Exception ex)
        {
            // Handled
            Console.WriteLine(ex);
        }

        isReceivingData = false;
    }
    
    
    /// <summary>
    /// Sends a <see cref="PongMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    public void SendPong()
    {
        Send(new PingMessage().ToBytes());
    }

    /// <summary>
    /// Sends an <see cref="InitializeMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    public void SendInitialize()
    {
        Send(new InitializeMessage().ToBytes());
    }
    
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
        
        Send(new ControllerInputMessage(segments).ToBytes());
    }

    /// <summary>
    /// Sends a <see cref="PanelInputMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    /// <param name="test">The state of the <c>Test</c> button.</param>
    /// <param name="service">The state of the <c>Service</c> button.</param>
    /// <param name="volumeUp">The state of the <c>Volume Up</c> button.</param>
    /// <param name="volumeDown">The state of the <c>Volume Down</c> button.</param>
    public void SendPanelInput(bool test, bool service, bool volumeUp, bool volumeDown)
    {
        Send(new PanelInputMessage(test, service, volumeUp, volumeDown).ToBytes());
    }

    /// <summary>
    /// Sends a <see cref="ReaderInputMessage"/> to the <see cref="IoClient"/>.
    /// </summary>
    /// <param name="success">Was the card scanned successfully?</param>
    /// <param name="id">The Id of the scanned card. Can be <see cref="String.Empty"/> if <paramref name="success"/> is <c>false</c>.</param>
    public void SendReaderInput(bool success, string id)
    {
        Send(new ReaderInputMessage(success, id).ToBytes());
    }

    
    /// <summary>
    /// Cleans up everything network-related.
    /// </summary>
    private void CleanUpNetworkResources()
    {
        stream?.Close();
        stream = null;
        
        client?.Close();
        client = null;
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

    /// <summary>
    /// Initializes the hardware the external software communicates with.
    /// </summary>
    protected virtual async Task<bool> Initialize() => true;
}