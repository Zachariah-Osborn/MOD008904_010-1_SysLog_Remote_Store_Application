using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SysLog_Remote_Store_Application
{
    internal class UserDatagramProtocol : NetworkProtocols
    {
        private UdpClient client;
        private CancellationTokenSource cancellationTokenSource;
        private Task listeningTask;

        public  UserDatagramProtocol(string protocolIPAddress, int protocolPort) : base(protocolIPAddress, protocolPort)
        {
        }

        

        public override void StartListener()
        {
            if (client != null)
            {
                throw new InvalidOperationException("Listener is already running.");
            }

            client = new UdpClient(new IPEndPoint(networkIPAddress, networkPort));
            cancellationTokenSource = new CancellationTokenSource();
            listeningTask = Task.Run(() => ReceiveLoop(client, cancellationTokenSource.Token));
        }

        private async Task ReceiveLoop(UdpClient udpClient, CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    UdpReceiveResult result = await udpClient.ReceiveAsync(cancellationToken);
                    string message = Encoding.UTF8.GetString(result.Buffer);
                    Messages.Enqueue($"{DateTime.Now:yyyy:MM:dd HH:mm:ss}: {result.RemoteEndPoint}: {message}");
                }
                catch (OperationCanceledException)
                {
                    break; // Exit the loop if cancellation is requested
                }
                catch (ObjectDisposedException)
                {
                    // Listener has been stopped, exit the loop
                    break;
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset)
                {
                    // Ignores error and continue listening for new messages
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error receiving UDP message: {ex.Message}");
                }
            }
            
        }

        public override async Task StopListenerAsync()
        {
            cancellationTokenSource?.Cancel();
            if (listeningTask != null)
                await listeningTask;

            client?.Dispose();
            cancellationTokenSource?.Dispose();

            client = null;
            cancellationTokenSource = null;
            listeningTask = null;
        }
    }
}
