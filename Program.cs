using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SysLog_Remote_Store_Application
{
    internal class Program
    {
        // States if a listener is active
        static string ActiveListener(bool active)
        {
            if (active)
            {
                return "Stop";
            }
            else
            {
                return "Start";
            }
        }
        
        static UserDatagramProtocol udpActive;
        static TransmissionControlProtocol tcpActive;

        static async Task ToggleUdpListener()
        {
            if (udpActive == null)
            {
                var udpListener = new UserDatagramProtocol(Configurations.Current.IpAddress, Configurations.Current.Port);
                udpListener.StartListener();
                udpActive = udpListener;
            }
            else
            {
                await udpActive.StopListenerAsync();
                udpActive = null;
            }
        }

        static async Task ToggleTcpListener()
        {
            if (tcpActive == null)
            {
                var tcpListener = new TransmissionControlProtocol(Configurations.Current.IpAddress, Configurations.Current.Port);
                tcpListener.StartListener();
                tcpActive = tcpListener;
            }
            else
            {
                await tcpActive.StopListenerAsync();
                tcpActive = null;
            }
        }

        static void ShowLog(string protocol)
        {
            string[] logLines = NetworkProtocols.ReadLogFile(protocol);

            if (logLines.Length == 0)
            {
                Console.WriteLine($"No {protocol} messages to display.");
            }

            foreach (string line in logLines)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static int GetSeverity(string message)
        {
            int start = message.IndexOf('<');
            int end = message.IndexOf('>');

            if (start >= 0 && end > start + 1 && end - start <= 4 && int.TryParse(message.AsSpan(start + 1, end - start - 1), out int severity) && severity >= 0 && severity <= 191)
            {
                return severity % 8;
            }
            return -1;
        }

        static void DisplayMessageWithColor(string message)
        {
            int severity = GetSeverity(message);
            if (severity < 0 || severity >= Configurations.Current.SeverityColour.Length)
            {
                Console.WriteLine(message);
                return;
            }

            Console.ForegroundColor = (ConsoleColor)Configurations.Current.SeverityColour[severity];
            Console.WriteLine(message);
            Console.ResetColor();
        }

        static async Task DisplayLiveFeed(NetworkProtocols listener,string protocol)
        {
            if (listener == null)
            {
                Console.WriteLine($"No {protocol} listener is active." +
                    $"\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            while (listener.Messages.TryDequeue(out _))
            {
            }
            
            Console.Clear();
            Console.WriteLine($"Displaying live feed for {protocol} messages. Press any key to stop...");

            while (!Console.KeyAvailable)
            {
                while (listener.Messages.TryDequeue(out string message)) 
                {
                    if (Configurations.Current.ipFilter != null && !message.Contains(Configurations.Current.ipFilter))
                    {
                        continue; // Skip messages that don't match the IP filter
                    }
                    if (Configurations.Current.severityFilter >= 0)
                    {
                        int severity = GetSeverity(message);
                        if (severity != Configurations.Current.severityFilter)
                        {
                            continue; // Skip messages that don't match the severity filter
                        }
                    }
                    DisplayMessageWithColor(message);
                }
                await Task.Delay(50);
            }

            Console.ReadKey(true); // Ends the live feed display when a key is pressed
        }

        static async Task Main(string[] args)
        {
            // MOD008904 010-1 SysLog Project Assignment
            // Zachariah Osborn

            // Pre-defined Variables and Loops
            bool programLoop = true;
            bool UDPActive = false;
            bool TCPActive = false;
            int userChoice;
            
            List<string> UDPListener = new List<string>();
            List<string> TCPListener = new List<string>();
            IPAddress address;

            // Program
            Configurations.Load();

            // Loops the program infinitely 
            while (programLoop)
            {
                // Error handling for incorrect inputs including anything outside the interger limit, incorrect format, Null inputs, and etc.
                try
                {
                    
                    Console.Write($"==============================================" +
                        $"\n\tSYSLOG SERVER REMOTE STORE APP" +
                        $"\n==============================================" +
                        $"\nCurrent Target: {Configurations.Current.IpAddress}:{Configurations.Current.Port}" +
                        $"\n----------------------------------------------" +
                        $"\n1. {ActiveListener(udpActive != null)} UDP Listener" +
                        $"\n2. Display UDP Messages" +
                        $"\n3. {ActiveListener(tcpActive != null)} TCP Listener" +
                        $"\n4. Display TCP Messages" +
                        $"\n5. Toggle Real-Time Live Feed (UDP)" +
                        $"\n6. Toggle Real-Time Live Feed (TCP)" +
                        $"\n7. Configure IP / Port / Colours / Filters" +
                        $"\n8. Exit" +
                        $"\n==============================================" +
                        $"\nInput: ");
                    userChoice = Convert.ToInt16(Console.ReadLine());
                    Console.Clear();
                    switch (userChoice)
                    {
                        case 1:
                            await ToggleUdpListener();
                            break;
                        case 2:
                            ShowLog("UDP");
                            Console.Clear();
                            break;
                        case 3:
                            await ToggleTcpListener();
                            break;
                        case 4:
                            ShowLog("TCP");
                            Console.Clear();
                            break;
                        case 5:
                            await DisplayLiveFeed(udpActive, "UDP");
                            Console.Clear();
                            break;
                        case 6:
                            await DisplayLiveFeed(tcpActive, "TCP");
                            Console.Clear();
                            break;
                        case 7:
                            Configurations.Configure();
                            Console.Clear();
                            break;
                        case 8:
                            if (udpActive != null)
                            {
                                await udpActive.StopListenerAsync();
                            }
                            if (tcpActive != null)
                            {
                                await tcpActive.StopListenerAsync();
                            }
                            programLoop = false;
                            break;
                        default:
                            Console.WriteLine("Range Error: Invalid Input");
                            break;
                    }
                }
                catch (OverflowException ex)
                {
                    Console.WriteLine($"Overflow Error: {ex.Message}");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Format Error: {ex.Message}");
                }
                catch (NullReferenceException ex)
                {
                    Console.WriteLine($"Null Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
