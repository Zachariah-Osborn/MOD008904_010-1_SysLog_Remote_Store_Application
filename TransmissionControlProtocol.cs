using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace SysLog_Remote_Store_Application
{
    internal class TransmissionControlProtocol : NetworkProtocols
    {
        public TransmissionControlProtocol(string protocolIPAddress, int protocolPort) : base(protocolIPAddress, protocolPort)
        {
        }

        private System.Net.Sockets.TcpListener listener;
        private CancellationTokenSource cancellationTokenSource;
        private Task listeningTask;

        private readonly ConcurrentDictionary<System.Net.Sockets.TcpClient, Task> clients = new();
        
        public override void StartListener()
        {
            if (listener != null)
            {
                throw new InvalidOperationException("Listener is already running.");
            }

            var startlListener = new System.Net.Sockets.TcpListener(networkIPAddress, networkPort);
            startlListener.Start();

            // Accept incoming connections in a separate task
            listener = startlListener;
            cancellationTokenSource = new CancellationTokenSource();
            listeningTask = Task.Run(() => AcceptConnectionsAsync(listener, cancellationTokenSource.Token));
        }

        public override Task StopListenerAsync()
        {
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
            }

            if (listeningTask != null)
            {
                return listeningTask;
            }

            throw new InvalidOperationException("Listener is not running.");
        }

        private async Task AcceptConnectionsAsync(System.Net.Sockets.TcpListener tcpListener, CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var client = await tcpListener.AcceptTcpClientAsync(cancellationToken);
                    string message = $"New TCP connection from {client.Client.RemoteEndPoint}";

                    Task handler = Task.Run(() => HandleClientAsync(client, cancellationToken));
                    clients[client] = handler;

                    if (handler.IsCompleted)
                    {
                        clients.TryRemove(client, out _);
                    }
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
                catch (SocketException) when (cancellationToken.IsCancellationRequested)
                {
                    // Listener has been stopped, exit the loop
                    break;
                }
                catch (Exception ex)
                {
                    Messages.Enqueue($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: Error accepting TCP connection: {ex.Message}");
                    await Task.Delay(100); // Optional: Delay before retrying to accept connections
                }
            }
        }

        private async Task HandleClientAsync(System.Net.Sockets.TcpClient client, CancellationToken cancellationToken)
        {
            using (client)
            {
                var stream = client.GetStream();
                var buffer = new byte[1024];
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                        if (bytesRead == 0)
                        {
                            break; // Client disconnected
                        }
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Messages.Enqueue($"{DateTime.Now:yyyy:MM:dd HH:mm:ss}: {client.Client.RemoteEndPoint}: {message}");
                    }
                    catch (OperationCanceledException)
                    {
                        break; // Exit the loop if cancellation is requested
                    }
                    catch (ObjectDisposedException)
                    {
                        // Stream has been closed, exit the loop
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error reading from TCP client: {ex.Message}");
                    }
                }
            }
        }
    }
}
