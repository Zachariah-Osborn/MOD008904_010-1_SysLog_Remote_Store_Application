using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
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
            string message = $"Handling TCP client from {client.Client.RemoteEndPoint}";

            try
            {
                using var reader = new System.IO.StreamReader(client.GetStream(), Encoding.UTF8);

                string line;
                while (!cancellationToken.IsCancellationRequested && (line = await reader.ReadLineAsync()) != null)
                {
                    if (line.Length == 0)
                    {
                        continue; // Skip empty lines
                    }
                    Record($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {client.Client.RemoteEndPoint}: {line}");
                }                        
            }
            catch (OperationCanceledException)
            {
            }
            catch (ObjectDisposedException)
            {
                // Stream has been closed
            }
            catch (IOException)
            {
                // Client disconnected
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset)
            {
                // Client disconnected
            }
            catch (Exception ex)
            {
                Messages.Enqueue($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: Error handling TCP client {client.Client.RemoteEndPoint}: {ex.Message}");
            }
            finally
            {
                clients.TryRemove(client, out _);
                client.Dispose();
            }
            
        }
    }
}
