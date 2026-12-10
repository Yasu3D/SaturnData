using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SaturnData.IO.Components;

namespace SaturnData.IO;

/// <summary>
/// A basic implementation of a TCP server to connect to the SATURN I/O client. 
/// </summary>
/// <remarks>
/// If you wish to initialize external hardware before reporting <c>Ready</c> to SATURN, you can inherit <see cref="IoServer"/> and override <see cref="InitializeHardware()"/>.
/// </remarks>
public class IoServer
{ 
    /// <summary>
    /// Creates a new instance of an <see cref="IoServer"/>.
    /// </summary>
    /// <param name="applicationName">The name of the external application to report to the <see cref="IoClient"/>.</param>
    public IoServer(string applicationName)
    {
        ApplicationName = applicationName;
    }
    
    /// <summary>
    /// The current state of the Controller Input.
    /// </summary>
    public ControllerInputComponent ControllerInput { get; } = new();
    /// <summary>
    /// The current state of the Controller Colors.
    /// </summary>
    public ControllerColorComponent ControllerColor { get; } = new();
    
    /// <summary>
    /// The current state of the Panel Input.
    /// </summary>
    public PanelInputComponent PanelInput { get; } = new();
    /// <summary>
    /// The current state of the Panel Colors.
    /// </summary>
    public PanelColorComponent PanelColor { get; } = new();
    
    /// <summary>
    /// The current state of the Reader Input.
    /// </summary>
    public ReaderInputComponent ReaderInput { get; } = new();
    /// <summary>
    /// The current state of the Reader Colors.
    /// </summary>
    public ReaderColorComponent ReaderColor { get; } = new();
    
    /// <summary>
    /// The name of the external application to report to the <see cref="IoClient"/>.
    /// </summary>
    public readonly string ApplicationName;
    
    /// <summary>
    /// The port SATURN communicates over by default.
    /// </summary>
    /// <remarks>
    /// <c>S T R N</c> in T9. 
    /// </remarks>
    public static readonly int Port = 7876;
    
    /// <summary>
    /// The IP Address SATURN communicates with by default.
    /// </summary>
    public static readonly IPAddress Address = IPAddress.Loopback;
    
    private Socket? listener;
    private Socket? connection;
    private bool isRunning = false;
    private bool isHandshakeCompleted = false;
    
    /// <summary>
    /// Starts the I/O server.
    /// </summary>
    public async void Start()
    {
        if (isRunning)
        {
            Console.WriteLine("Server is already running. To restart, call Stop(), then Start().");
            return;
        }
        
        isRunning = true;
        listener = new(SocketType.Stream, ProtocolType.Tcp);
        
        listener.Bind(new IPEndPoint(IPAddress.Any, Port));
        listener.Listen(1);
        
        while (isRunning)
        {
            Console.WriteLine("Waiting for a client to connect...");

            isHandshakeCompleted = false;
            connection = await listener.AcceptAsync();
            
            Console.WriteLine("Client has connected, attempting handshake...");

            bool success = await handshake(connection);
            if (!success)
            {
                await Disconnect(false);
                
                Console.WriteLine("Handshake was unsuccessful, connection closed.");
                continue;
            }
            
            Console.WriteLine("Handshake successful, beginning standard communication.");

            isHandshakeCompleted = true;
            await ReceiveLoop();
            continue;

            async Task<bool> handshake(Socket c)
            {
                try
                {
                    byte[] buffer = new byte[2048];
                    int read;
                    
                    // -- Receive Ping --
                    read = await c.ReceiveAsync(buffer, SocketFlags.None);
                    if (read != 9 || buffer[0] != (byte)IoMessageType.Ping)
                    {
                        throw new("Handshake failed: No 'Ping' message was received.");
                    }
                    
                    // -- Send Pong --
                    await Send(PongMessage);

                    // -- Receive Initialize --
                    read = await c.ReceiveAsync(buffer, SocketFlags.None);
                    if (read != 3 || buffer[0] != (byte)IoMessageType.Initialize)
                    {
                        throw new("Handshake failed: No 'Initialize' message was received.");
                    }

                    // -- Send Ready --
                    bool initializationSuccessful = await InitializeHardware();
                    await Send(ReadyMessage(initializationSuccessful));

                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return false;
                }
            }
        }
    }

    /// <summary>
    /// Stops the I/O server.
    /// </summary>
    public async void Stop()
    {
        isRunning = false;
        isHandshakeCompleted = false;

        await Disconnect(true);
        
        listener?.Dispose();
        listener = null;
    }

    /// <summary>
    /// Disconnects the current <see cref="IoClient"/>.
    /// </summary>
    public async Task Disconnect()
    {
        await Disconnect(true);
    }

    private async Task Disconnect(bool notify)
    {
        if (notify)
        {
            await Send(ServerDisconnectedMessage);
            await Task.Delay(50);
        }
        
        connection?.Dispose();
        connection = null;
        
        Console.WriteLine("Client has been disconnected.");
    }
    
    /// <summary>
    /// Sends encoded data to the connected <see cref="IoClient"/>.
    /// </summary>
    /// <param name="data">The data to send.</param>
    private async Task Send(byte[] data)
    {
        if (connection == null)
        {
            Console.WriteLine("Data could not be sent. Not connected.");
            return;
        }

        try { await connection.SendAsync(data, SocketFlags.None); }
        catch (SocketException) { }
    }

    /// <summary>
    /// Serializes and sends encoded data to the connected <see cref="IoClient"/>
    /// </summary>
    /// <param name="component">The component state to serialize and send.</param>
    public async Task Send(IoComponent component)
    {
        if (!isHandshakeCompleted) return;
        await Send(component.ToBytes());
    }
    
    private async Task ReceiveLoop()
    {
        byte[] buffer = new byte[2048];
        while (connection != null)
        {
            try
            {
                int read = await connection.ReceiveAsync(buffer, SocketFlags.None);
                if (read == 0) continue;
                
                Console.WriteLine("Data Received!");
                
                IoMessageType messageType = (IoMessageType)buffer[0];
                ushort length = BitConverter.ToUInt16(buffer, 1);

                if (messageType == IoMessageType.ControllerColor && length == 1440)
                {
                    ControllerColor.FromBytes(buffer[..read]);
                    continue;
                }

                if (messageType == IoMessageType.PanelColor && length == 3)
                {
                    PanelColor.FromBytes(buffer[..read]);
                    continue;
                }
                
                if (messageType == IoMessageType.ReaderColor && length == 3)
                {
                    ReaderColor.FromBytes(buffer[..read]);
                    continue;
                }

                if (messageType == IoMessageType.ClientDisconnected)
                {
                    await Disconnect(false);
                }
            }
            catch (SocketException)
            {
                await Disconnect(false);
                break;
            }
            catch (ObjectDisposedException)
            {
                await Disconnect(false);
                return;
            }
        }
    }

    /// <summary>
    /// Initializes the associated hardware during the handshake, before sending the <c>Ready</c> message.
    /// </summary>
    /// <returns><c>true</c> if hardware initialization was successful, <c>false</c> if unsuccessful.</returns>
    protected virtual Task<bool> InitializeHardware() => Task.FromResult(true);

    private byte[] PongMessage
    {
        get
        {
            byte[] payload = Encoding.ASCII.GetBytes(ApplicationName);
            return [ (byte)IoMessageType.Pong, .. BitConverter.GetBytes((ushort)payload.Length), ..payload ];
        }
    }
    
    private static byte[] ServerDisconnectedMessage => [ (byte)IoMessageType.ServerDisconnected, 0x00, 0x00 ];
    
    private static byte[] ReadyMessage(bool success) => [ (byte)IoMessageType.Ready, 0x00, 0x01, (byte)(success ? 0xFF : 0x00) ];
    
    /*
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
    protected virtual async Task<bool> Initialize() => true;*/
}