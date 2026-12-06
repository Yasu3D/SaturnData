using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SaturnData.IO.Messages;

namespace SaturnData.IO;

// TODO: index math for controller might be wrong
/// <summary>
/// A basic implementation of a TCP client to connect to the SATURN I/O server. 
/// </summary>
public class IoClient
{
    // TODO: handle server closing properly.
    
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
    }
}