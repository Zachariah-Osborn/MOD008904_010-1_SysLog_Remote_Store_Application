using System;
using System.IO;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SysLog_Remote_Store_Application
{
    internal abstract class NetworkProtocols
    {
        protected IPAddress networkIPAddress;
        protected int networkPort;

        public ConcurrentQueue<string> Messages { get; } = new();

        protected NetworkProtocols(string protocolIPAddress, int protocolPort)
        {
            if (!IPAddress.TryParse(protocolIPAddress, out var parsed))
            {
                throw new ArgumentException("Invalid IP address format.", nameof(protocolIPAddress));
            }
            if  (protocolPort < 0 || protocolPort > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(protocolPort), "Port number must be between 0 and 65535.");
            }

            networkIPAddress = parsed;
            networkPort = protocolPort;
        }

        public abstract void StartListener();
        public abstract Task StopListenerAsync();
    }
}
