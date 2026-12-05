using System.Runtime.InteropServices;

namespace SaturnData.IO.Messages;

    /// <summary>
    /// Represents the operator input data that is received from a I/O panel.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PanelInputMessage
    {
        public PanelInputMessage(bool test, bool service, bool volumeUp, bool volumeDown)
        {
            IoMessageType = IoMessageType.PanelInput;
            Length = 4;
            
            Test = test;
            Service = service;
            VolumeUp = volumeUp;
            VolumeDown = volumeDown;
        }
        
        /// <summary>
        /// The identifier byte for this type of I/O message.
        /// </summary>
        [MarshalAs(UnmanagedType.U1)]
        public IoMessageType IoMessageType;
        
        /// <summary>
        /// The number of bytes the message payload contains.
        /// </summary>
        public ushort Length;
        
        /// <summary>
        /// Is the Test button currently pressed?
        /// </summary>
        public bool Test;
        
        /// <summary>
        /// Is the Service button currently pressed?
        /// </summary>
        public bool Service;
        
        /// <summary>
        /// Is the Volume Up button currently pressed?
        /// </summary>
        public bool VolumeUp;
        
        /// <summary>
        /// Is the Volume Down button currently pressed?
        /// </summary>
        public bool VolumeDown;
    }