using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using SaturnData.IO.Components;

namespace SaturnData.IO;

// TODO:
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
                
                Console.WriteLine("ERROR: Handshake was unsuccessful, connection closed.");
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
                        throw new("ERROR: Handshake failed: No 'Ping' message was received.");
                    }
                    
                    // -- Send Pong --
                    await Send(PongMessage);

                    // -- Receive Initialize --
                    read = await c.ReceiveAsync(buffer, SocketFlags.None);
                    if (read != 3 || buffer[0] != (byte)IoMessageType.Initialize)
                    {
                        throw new("ERROR: Handshake failed: No 'Initialize' message was received.");
                    }

                    // -- Send Ready --
                    IoHardwareInitResult initResult = await InitializeHardware();
                    await Send(ReadyMessage(initResult));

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
        catch (SocketException)
        {
            await Disconnect(false);
        }
        catch (ObjectDisposedException)
        {
            await Disconnect(false);
        }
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
                if (read == 0)
                {
                    Console.WriteLine("Read 0");
                    continue;
                }
                
                //Console.WriteLine("Data Received!");
                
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
    /// Initializes any associated hardware during the handshake, before sending the <c>Ready</c> message.
    /// </summary>
    /// <returns>A (bool, bool) tuple, where <c>true</c> for each component means hardware initialization was successful, and <c>false</c> means it was unsuccessful.</returns>
    protected virtual Task<IoHardwareInitResult> InitializeHardware() => Task.FromResult(new IoHardwareInitResult(true, true));

    private byte[] PongMessage
    {
        get
        {
            byte[] payload = Encoding.ASCII.GetBytes(ApplicationName);
            return [ (byte)IoMessageType.Pong, .. BitConverter.GetBytes((ushort)payload.Length), ..payload ];
        }
    }
    
    private static byte[] ServerDisconnectedMessage => [ (byte)IoMessageType.ServerDisconnected, 0x00, 0x00 ];
    
    private static byte[] ReadyMessage(IoHardwareInitResult result)
    {
        return
        [
            (byte)IoMessageType.Ready, 
            0x00, 0x02,
            (byte)(result.IsInputHardwareInitialized ? 0xFF : 0x00),
            (byte)(result.IsColorHardwareInitialized ? 0xFF : 0x00),
        ];
    }
}