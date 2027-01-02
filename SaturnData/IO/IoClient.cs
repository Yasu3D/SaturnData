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
    /// Invoked when the <see cref="IoClient"/> receives a controller input from the <see cref="IoServer"/>.
    /// </summary>
    public event EventHandler? ControllerInputReceived;
    
    /// <summary>
    /// Invoked when the <see cref="IoClient"/> receives a panel input from the <see cref="IoServer"/>.
    /// </summary>
    public event EventHandler? PanelInputReceived;
    
    /// <summary>
    /// Invoked when the <see cref="IoClient"/> receives a reader input from the <see cref="IoServer"/>.
    /// </summary>
    public event EventHandler? ReaderInputReceived;
    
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
    
    /// <summary>
    /// Is the Client connected to an <see cref="IoServer"/>, and has the handshake completed?
    /// </summary>
    public bool IsConnectedAndTalking { get; private set; } = false;
    
    private Socket? connection;
    private const int HeaderLength = 3;

    /// <summary>
    /// Attempts to connect to an <see cref="IoServer"/> within a specified time, using its default Address and Port.
    /// </summary>
    /// <returns><c>true</c> if the connection is successful.</returns>
    public async Task<(bool success, IoHardwareInitResult hardware)> Connect()
    {
        try
        {
            await Disconnect(true);

            connection = new(SocketType.Stream, ProtocolType.Tcp);
            await connection.ConnectAsync(new IPEndPoint(IoServer.Address, IoServer.Port));

            if (!connection.Connected)
            {
                throw new("Connection attempt failed.");
            }

            Console.WriteLine("Connection successful, attempting handshake...");

            (bool success, IoHardwareInitResult hardware) result = await handshake();
            if (result.success == false)
            {
                throw new("ERROR: Handshake attempt failed.");
            }

            if (result.hardware.IsInputHardwareInitialized == false)
            {
                throw new("ERROR: Input hardware failed to initialize.");
            }

            if (result.hardware.IsColorHardwareInitialized == false)
            {
                Console.WriteLine("WARNING: Color hardware failed to initialize.");
            }

            Console.WriteLine("Handshake successful, beginning standard communication.");

            IsConnectedAndTalking = true;
            ReceiveLoop();
            return new(true, result.hardware);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            await Disconnect(false);
            return (false, new(false, false));
        }

        async Task<(bool success, IoHardwareInitResult hardware)> handshake()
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
                    throw new("ERROR: Handshake failed: Server response invalid. No 'Pong' message was received.");
                }

                // -- Set Application Name --
                try
                {
                    ServerApplicationName = Encoding.ASCII.GetString(buffer[3..]);
                }
                catch
                {
                    throw new("ERROR: Handshake failed: Could not read application name.");
                }

                // -- Send Initialize --
                await Send(InitializeMessage);

                // -- Receive Ready --
                read = await connection.ReceiveAsync(buffer, SocketFlags.None);
                if (read != 5 || buffer[0] != (byte)IoMessageType.Ready)
                {
                    throw new("ERROR: Handshake failed: Server response invalid. No 'Ready' message was received.");
                }

                bool isInputInitialized = buffer[3] == 0xFF;
                bool isColorInitialized = buffer[4] == 0xFF;
                if (!isInputInitialized && !isColorInitialized)
                {
                    throw new("ERROR: Handshake failed: Hardware initialization was unsuccessful.");
                }

                return new(true, new(isInputInitialized, isColorInitialized));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return new(false, new(false, false));
            }
        }
    }

    /// <summary>
    /// Closes any ongoing connection to an <see cref="IoServer"/>,
    /// and notifies the server.
    /// </summary>
    public async Task Disconnect()
    {
        await Disconnect(true);
    }

    /// <summary>
    /// Closes any ongoing connection to an <see cref="IoServer"/>.
    /// </summary>
    /// <param name="notify">Should the <see cref="IoServer"/> be notified of the disconnect?</param>
    private async Task Disconnect(bool notify)
    {
        if (notify)
        {
            await Send(ClientDisconnected);
            await Task.Delay(50);
        }
        
        IsConnectedAndTalking = false;
        
        ControllerInput.Reset();
        PanelInput.Reset();
        ReaderInput.Reset();
        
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
        if (!IsConnectedAndTalking) return;
        await Send(component.ToBytes());
    }

    /// <summary>
    /// Reads the exact number of bytes from the socket, and stores them in a buffer.
    /// </summary>
    /// <param name="buffer">The buffer that data will be stored in.</param>
    /// <param name="offset">The offset within buffer that data will start to be stored at.</param>
    /// <param name="count">The number of bytes to read</param>
    /// <returns><c>true</c> If data was read from the socket</returns>
    private async Task<bool> ReceiveExactAsync(byte[] buffer, int offset, int count)
    {
        if (connection == null)
        {
            return false;
        }

        int received = 0;
        while (received < count)
        {
            int read = await connection.ReceiveAsync(
                new ArraySegment<byte>(buffer, offset + received, count - received),
                SocketFlags.None);
            if (read == 0)
            {
                return false;
            }
            received += read;
        }

        return true;
    }
    
    private async void ReceiveLoop()
    {
        byte[] buffer = new byte[2048];
        while (connection != null && connection.Connected)
        {
            try
            {
                if (!await ReceiveExactAsync(buffer, 0, HeaderLength))
                {
                    continue;
                }

                IoMessageType messageType = (IoMessageType)buffer[0];
                ushort length = BitConverter.ToUInt16(buffer, 1);

                if (length > 0 && !await ReceiveExactAsync(buffer, HeaderLength, length))
                {
                    continue;
                }

                if (messageType == IoMessageType.ControllerInput && length == 240)
                {
                    ControllerInput.FromBytes(buffer[..(HeaderLength + length)]);
                    ControllerInputReceived?.Invoke(this, EventArgs.Empty);
                    continue;
                }

                if (messageType == IoMessageType.PanelInput && length == 4)
                {
                    PanelInput.FromBytes(buffer[..(HeaderLength + length)]);
                    PanelInputReceived?.Invoke(this, EventArgs.Empty);
                    continue;
                }

                if (messageType == IoMessageType.ReaderInput && length >= 1)
                {
                    ReaderInput.FromBytes(buffer[..(HeaderLength + length)]);
                    ReaderInputReceived?.Invoke(this, EventArgs.Empty);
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
            return [ (byte)IoMessageType.Ping, ..BitConverter.GetBytes((ushort)payload.Length), ..payload ];
        }
    }
    
    private static byte[] ClientDisconnected => [ (byte)IoMessageType.ClientDisconnected, 0x00, 0x00 ];
    
    private static byte[] InitializeMessage => [ (byte)IoMessageType.Initialize, 0x00, 0x00 ];
}