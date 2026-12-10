using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SaturnData.IO.Components;

namespace SaturnData.IO;

/// <summary>
/// A basic implementation of a TCP client to connect to the SATURN I/O server. 
/// </summary>
public class IoClient
{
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
    /// The name of the external application that was reported to this <see cref="IoClient"/>.
    /// </summary>
    public string ServerApplicationName { get; private set; } = "";
    
    private Socket? connection;
    private bool isHandshakeCompleted = false;
    
    /// <summary>
    /// Attempts to connect to an <see cref="IoServer"/> within a specified time, using its default Address and Port.
    /// </summary>
    /// <returns><c>true</c> if the connection is successful.</returns>
    public async Task<bool> Connect()
    {
        await Disconnect(true);

        connection = new(SocketType.Stream, ProtocolType.Tcp);
        await connection.ConnectAsync(new IPEndPoint(IoServer.Address, IoServer.Port));

        if (!connection.Connected)
        {
            Console.WriteLine("Connection attempt failed.");
            
            await Disconnect(false);
            return false;
        }
        
        //Console.WriteLine("Attempting to connect...");
        //connection = new(SocketType.Stream, ProtocolType.Tcp);
        //
        //Task connectionTask = connection.ConnectAsync(new IPEndPoint(IoServer.Address, IoServer.Port));
        //Task timeoutTask = Task.Delay(timeout, cancellationToken);
        //while (!connectionTask.IsCompleted && !timeoutTask.IsCompleted && !cancellationToken.IsCancellationRequested)
        //{
        //    await Task.Yield();
        //}
        //
        //if (!connectionTask.IsCompleted || !connection.Connected || timeoutTask.IsCompleted || cancellationToken.IsCancellationRequested)
        //{
        //    Console.WriteLine("Connection attempt failed, timed out or was canceled.");
        //    
        //    await Disconnect(false);
        //    return false;
        //}
        
        Console.WriteLine("Connection successful, attempting handshake...");

        bool result = await handshake();
        if (result == false)
        {
            Console.WriteLine("Handshake attempt failed.");
            
            await Disconnect(false);
            return false;
        }
        
        Console.WriteLine("Handshake successful, beginning standard communication.");

        isHandshakeCompleted = true;
        ReceiveLoop();
        return true;

        async Task<bool> handshake()
        {
            try
            {
                byte[] buffer = new byte[2048];
                int read;
                
                // -- Send Ping --
                await Send(PingMessage);

                // -- Receive Pong --
                read = await connection.ReceiveAsync(buffer, SocketFlags.None);
                if (read < 3 || buffer[0] != (byte)IoMessageType.Pong)
                {
                    throw new("Handshake failed: No 'Pong' message was received.");
                }

                // -- Set Application Name --
                try
                {
                    ServerApplicationName = Encoding.ASCII.GetString(buffer[3..]);
                }
                catch
                {
                    throw new("Handshake failed: Could not read application name.");
                }

                // -- Send Initialize --
                await Send(InitializeMessage);

                // -- Receive Ready --
                read = await connection.ReceiveAsync(buffer, SocketFlags.None);
                if (read != 4 || buffer[0] != (byte)IoMessageType.Ready)
                {
                    throw new("Handshake failed: No 'Ready' message was received.");
                }

                bool success = buffer[3] == 0xFF;
                if (!success)
                {
                    throw new("Handshake failed: Initialization was unsuccessful.");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }

    /// <summary>
    /// Closes any ongoing connection to an <see cref="IoServer"/>.
    /// </summary>
    public async Task Disconnect()
    {
        await Disconnect(true);
    }

    private async Task Disconnect(bool notify)
    {
        if (notify)
        {
            await Send(ClientDisconnected);
            await Task.Delay(50);
        }
        
        isHandshakeCompleted = false;
        
        connection?.Dispose();
        connection = null;
        
        Console.WriteLine("Client has disconnected from the server.");
    }
    
    /// <summary>
    /// Sends encoded data to the connected <see cref="IoServer"/>.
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
    
    private async void ReceiveLoop()
    {
        byte[] buffer = new byte[2048];
        while (connection != null && connection.Connected)
        {
            try
            {
                int read = await connection.ReceiveAsync(buffer, SocketFlags.None);
                if (read == 0) continue;
                
                Console.WriteLine("Data Received!");

                IoMessageType messageType = (IoMessageType)buffer[0];
                ushort length = BitConverter.ToUInt16(buffer, 1);

                if (messageType == IoMessageType.ControllerInput && length == 240)
                {
                    Console.WriteLine("Controller Input!");
                    ControllerInput.FromBytes(buffer[..read]);
                    continue;
                }

                if (messageType == IoMessageType.PanelInput && length == 4)
                {
                    PanelInput.FromBytes(buffer[..read]);
                    continue;
                }

                if (messageType == IoMessageType.ReaderInput && length >= 1)
                {
                    ReaderInput.FromBytes(buffer[..read]);
                    
                    Console.WriteLine($"{ReaderInput.Success} {ReaderInput.CardId}");
                    
                    continue;
                }

                if (messageType == IoMessageType.ServerDisconnected)
                {
                    await Disconnect(false);
                }
            }
            catch (SocketException)
            {
                await Disconnect(false);
                return;
            }
            catch (ObjectDisposedException)
            {
                await Disconnect(false);
                return;
            }
        }
    }

    private static byte[] PingMessage
    {
        get
        {
            byte[] payload = Encoding.ASCII.GetBytes("SATURN");
            return [ (byte)IoMessageType.Ping, .. BitConverter.GetBytes((ushort)payload.Length), ..payload ];
        }
    }
    
    private static byte[] ClientDisconnected => [ (byte)IoMessageType.ClientDisconnected, 0x00, 0x00 ];
    
    private static byte[] InitializeMessage => [ (byte)IoMessageType.Initialize, 0x00, 0x00 ];

    /*

    /// <summary>
    /// Invoked whenever the card reader reports a card scan.
    /// </summary>
    public event EventHandler<(bool, string)> CardScanned;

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

    private bool isReceivingData;

    private TcpClient? client = null;

    private static NetworkStream? stream = null;
    private static readonly byte[] Buffer = new byte[2048];

    /// <summary>
    /// Tries to connect to an <see cref="IoServer"/>.
    /// </summary>
    /// <param name="timeoutThreshold">How long to wait for a successful connection, before the attempt times out.</param>
    /// <returns><c>true</c> if the client successfully connects to an <see cref="IoServer"/>.<br/>
    /// <c>false</c> if it times out, or an error occurs.</returns>
    public async Task<bool> TryConnect(float timeoutThreshold, CancellationToken cancellationToken)
    {
        // TODO: explicitly disconnect
        CleanUpNetworkResources();

        TcpClient? newClient = null;
        NetworkStream? newStream = null;

        try
        {
            newClient = new();
            Task connectAsync = newClient.ConnectAsync(IPAddress.Loopback, IoServer.Port);

            float time = 0;
            while (!connectAsync.IsCompleted && time < timeoutThreshold)
            {
                if (cancellationToken.IsCancellationRequested) break;

                time += 0.1f;
                await Task.Delay(100, cancellationToken);
            }

            if (time >= timeoutThreshold || cancellationToken.IsCancellationRequested)
            {
                throw new();
            }

            newStream = newClient.GetStream();

            byte[] buffer = new byte[Buffer.Length];
            newClient.SendBufferSize = Buffer.Length;
            newClient.ReceiveBufferSize = Buffer.Length;

            // Ping
            byte[] data = new PingMessage().ToBytes();
            await newStream.WriteAsync(data, 0, data.Length);

            // Pong
            await newStream.ReadAsyncExactly(buffer, 0, 3);
            IoMessageType messageType = (IoMessageType)buffer[0];

            if (messageType != IoMessageType.Pong)
            {
                throw new();
            }

            // Initialize
            data = new InitializeMessage().ToBytes();
            await newStream.WriteAsync(data, 0, data.Length);

            // Ready
            await newStream.ReadAsyncExactly(buffer, 0, 3);
            messageType = (IoMessageType)buffer[0];

            if (messageType != IoMessageType.Ready)
            {
                throw new();
            }

            client = newClient;
            stream = newStream;

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            CleanUpNetworkResources();

            newStream?.Close();
            newClient?.Close();

            return false;
        }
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
        catch
        {
            // Handled.
        }
    }

    /// <summary>
    /// Reads the <see cref="client">TcpClient</see>'s <see cref="NetworkStream"/> to receive new messages.
    /// </summary>
    /// <remarks>
    /// Needs to be <b>manually called</b> at the desired frequency. (125hz by default)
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

            if (messageType == IoMessageType.ControllerInput)
            {
                await stream.ReadAsyncExactly(Buffer, 0, 2);
                ushort messageLength = BitConverter.ToUInt16(Buffer, 0);

                await stream.ReadAsyncExactly(Buffer, 0, messageLength);

                for (int x = 0; x < 60; x++)
                for (int y = 0; y < 4; y++)
                {
                    Segments[x, y] = Buffer[x * 4 + y] > 0;
                }
            }

            else if (messageType == IoMessageType.PanelInput)
            {
                await stream.ReadAsyncExactly(Buffer, 0, 2);
                ushort messageLength = BitConverter.ToUInt16(Buffer, 0);

                await stream.ReadAsyncExactly(Buffer, 0, messageLength);

                Test = Buffer[0] > 0;
                Service = Buffer[1] > 0;
                VolumeUp = Buffer[2] > 0;
                VolumeDown = Buffer[3] > 0;
            }

            else if (messageType == IoMessageType.ReaderInput)
            {
                await stream.ReadAsyncExactly(Buffer, 0, 2);
                ushort messageLength = BitConverter.ToUInt16(Buffer, 0);

                await stream.ReadAsyncExactly(Buffer, 0, messageLength);

                bool success = Buffer[0] > 0;
                string id = Encoding.ASCII.GetString(Buffer, 1, messageLength - 1);

                CardScanned?.Invoke(this, (success, id));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }

        isReceivingData = false;
    }


    /// <summary>
    /// Sends a <see cref="PingMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    public void SendPing()
    {
        Send(new PingMessage().ToBytes());
    }

    /// <summary>
    /// Sends a <see cref="ReadyMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    public void SendReady()
    {
        Send(new ReadyMessage().ToBytes());
    }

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
    public void SendPanelColor(Color color)
    {
        Send(new PanelColorMessage(color).ToBytes());
    }

    /// <summary>
    /// Sends a <see cref="ReaderColorMessage"/> to the <see cref="IoServer"/>.
    /// </summary>
    /// <param name="color">The <see cref="Color"/> to send.</param>
    public void SendReaderColor(Color color)
    {
        Send(new ReaderColorMessage(color).ToBytes());
    }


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
    /// Resets the I/O state back to its default values. (everything off)
    /// </summary>
    private void ResetState()
    {
        Test = false;
        Service = false;
        VolumeUp = false;
        VolumeDown = false;

        Segments = new bool[60, 4];
    }*/
}