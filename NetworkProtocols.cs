using System;
using System.IO;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Linq;

namespace SysLog_Remote_Store_Application
{
    internal abstract class NetworkProtocols
    {
        protected IPAddress networkIPAddress;
        protected int networkPort;

        public ConcurrentQueue<string> Messages { get; } = new();

        private static readonly string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SysLogMessages.txt");
        private static readonly object fileLock = new object();

        protected void Record(string message)
        {
            Messages.Enqueue(message);

            try
            {
                lock (fileLock)
                {
                    File.AppendAllText(logFilePath, message + Environment.NewLine);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
            {
                Messages.Enqueue($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: Error writing to log file: {ex.Message}");
            }
        }

        public static string[] ReadLogFile(string protocol)
        {
            lock (fileLock)
            {
                if (!File.Exists(logFilePath))
                {
                    return Array.Empty<string>();
                }
                return File.ReadAllLines(logFilePath).Where(l => l.Contains($"[{protocol}]")).ToArray();
            }
        }

        protected NetworkProtocols(string protocolIPAddress, int protocolPort)
        {
            if (!IPAddress.TryParse(protocolIPAddress, out var parsed))
            {
                throw new ArgumentException("Invalid IP address format.", nameof(protocolIPAddress));
            }
            if  (protocolPort < 1 || protocolPort > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(protocolPort), "Port number must be between 1 and 65535.");
            }

            networkIPAddress = parsed;
            networkPort = protocolPort;
        }

        public abstract void StartListener();
        public abstract Task StopListenerAsync();
    }
}
