using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml.Schema;

namespace SysLog_Remote_Store_Application
{    
    internal class Configurations
    {
        public string fileName = "config.json";
        public string[] severityName = ["Emergency", "Alert", "Critical", "Error", "Warning", "Notice", "Information", "Debug"];
        public int[] severityColour = [12, 12, 12, 6, 14, 9, 10, 7]; // Range: 0 - 15
        public string ipAddress = "127.0.0.1";
        public int port = 514;

        public string ipFilter;
        public int severityFilter = -2;

        public string IpAddress
        {
            get { return ipAddress; }
            set { ipAddress = value; }
        }

        public int Port
        {
            get { return port; }
            set { port = value; }
        }

        public string[] ServerityName
        {
            get { return severityName; }
            set { severityName = value; }
        }

        public int[] SeverityColour
        {
            get { return severityColour; }
            set { severityColour = value; }
        }

        public string IpFilter
        {
            get { return ipFilter; }
            set { ipFilter = value; }
        }

        public int SeverityFilter
        {
            get { return severityFilter; }
            set { severityFilter = value; }
        }

        public Configurations()
        {
        }
        
        public static Configurations Current { get; private set; } = new ();

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        private const string FileName = "config.json";
        public static void Load()
        {
            if (File.Exists(FileName))
            {
                try
                {
                    Current = JsonSerializer.Deserialize<Configurations>(File.ReadAllText(FileName), Options) ?? new();
                    return;
                }
                catch (JsonException) { }
            }
           Current  = new();
           Save();
        }

        public static void Save()
        {
            File.WriteAllText(FileName, JsonSerializer.Serialize(Current, Options));
        }

        private static bool IsStrictIp(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress) || !IPAddress.TryParse(ipAddress, out var ip))
                return false;

            if (ip.AddressFamily == AddressFamily.InterNetwork)
                return ip.ToString() == ipAddress;

            return true;
        }

        private static void IPAddressChanger()
        {
            bool looping = true;
            Configurations defaults = Configurations.Current;
            string userInput;

            while (looping)
            {
                try
                {
                    Console.Clear();
                    Console.Write($"Current IP Address: {defaults.IpAddress}" +
                        $"\n\nSet New IP Address (-1 to exit): ");
                    userInput = Console.ReadLine();
                    if (userInput == "-1")
                    {
                        return;
                    }
                    if (IsStrictIp(userInput))
                    {
                        defaults.IpAddress = userInput!;
                        Configurations.Save();
                        Console.WriteLine("IP address updated.");
                    }
                    else
                    {
                        Console.WriteLine("Error invalid input");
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

        private static void PortChanger()
        {
            bool looping = true;
            Configurations defaults = Configurations.Current;
            int userInput;
            while (looping)
            {
                try
                {
                    Console.Clear();
                    Console.Write($"Current Port: {defaults.Port}" +
                        $"\n\nSet New Port (-1 to exit): ");
                    userInput = Convert.ToInt32(Console.ReadLine());
                    if (userInput == -1)
                    {
                        return;
                    }
                    if (userInput < 65536 && userInput > 0)
                    {
                        defaults.Port = userInput;
                        Configurations.Save();
                        Console.WriteLine("Port updated.");
                    }
                    else
                    {
                        Console.WriteLine("Error invalid input");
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

        private static string ColourNameString(int colour)
        {
            switch (colour)
            {
                case 0:
                    return "0 - Black";
                case 1:
                    return "1 - Dark Blue";
                case 2:
                    return "2 - Dark Green";
                case 3:
                    return "3 - Dark Cyan";
                case 4:
                    return "4 - Dark Red";
                case 5:
                    return "5 - Dark Magenta";
                case 6:
                    return "6 - Dark Yellow";
                case 7:
                    return "7 - Grey";
                case 8:
                    return "8 - Dark Grey";
                case 9:
                    return "9 - Blue";
                case 10:
                    return "10 - Green";
                case 11:
                    return "11 - Cyan";
                case 12:
                    return "12 - Red";
                case 13:
                    return "13 - Magenta";
                case 14:
                    return "14 - Yellow";
                case 15:
                    return "15 - White";
                default:
                    return "Error: Invalid Output";
            }
        }

        private static void ErrorConsoleColours()
        {
            
            bool looping = true;
            Configurations defaults = Configurations.Current;
            string[] colourName = defaults.ServerityName;
            int[] colourCode = defaults.SeverityColour;
            int userInput;


            while (looping)
            {
                for (int i = 0; i < 8; i++)
                {
                    try
                    {
                        Console.Clear();
                        Console.Write($"Colour Codes: " +
                            $"\n0 - Black, 1 - Dark Blue, 2 - Dark Green, 3 - Dark Cyan, 4 - Dark Red" +
                            $"\n5 - Dark Magenta, 6 - Dark Yellow, 7 - Grey, 8 - Dark Grey, 9 - Blue" +
                            $"\n10 - Green, 11 - Cyan, 12 - Red, 13 - Magenta, 14 - Yellow, 15 - White" +
                            $"\n\nSeverity Name: {colourName[i]}" +
                            $"\nSeverity Colour: {ColourNameString(colourCode[i])}" +
                            $"\n\nSet New Colour (-1 to exit, -2 to skip to next): ");
                        userInput = Convert.ToInt16(Console.ReadLine());
                        if (userInput == -1)
                        {
                            return;
                        }
                        else if (userInput == -2)
                        {
                            continue;
                        }
                        else if (userInput < 16 && userInput >= 0) 
                        {
                            defaults.severityColour[i] = userInput;
                            Configurations.Save();
                        }
                        else
                        {
                            Console.WriteLine("Error invalid input");
                            i--;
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
        
        public static void IPfilter()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.Write($"Current IP Filter: {Configurations.Current.IpFilter}" +
                        $"\n\nSet New IP Filter (-2 to clear) (-1 to exit): ");
                    string userInput = Console.ReadLine();
                    if (userInput == "-1")
                    {
                        return;
                    }
                    else if (userInput == "-2")
                    {
                        Configurations.Current.IpFilter = null!;
                        Configurations.Save();
                        Console.WriteLine("IP filter updated.");
                    }
                    if (IsStrictIp(userInput))
                    {
                        Configurations.Current.IpFilter = userInput!;
                        Configurations.Save();
                        Console.WriteLine("IP filter updated.");
                    }
                    else
                    {
                        Console.WriteLine("Error invalid input");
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

        public static void SeverityLevelFilter()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.Write($"Current Severity Level Filter: {EmptyFilter(Configurations.Current.SeverityFilter)}" +
                        $"\n\nSet New Severity Level Filter (Type any negative integer to clear filter) (-1 to exit): ");
                    int userInput = Convert.ToInt32(Console.ReadLine());
                    if (userInput == -1)
                    {
                        return;
                    }
                    if (userInput < 8 && userInput >= 0)
                    {
                        Configurations.Current.SeverityFilter = userInput;
                        Configurations.Save();
                        Console.WriteLine("Severity level filter updated.");
                    }
                    else if (userInput < 0)
                    {
                        Configurations.Current.SeverityFilter = -2;
                        Configurations.Save();
                        Console.WriteLine("Severity level filter cleared.");
                    }
                    else
                    {
                        Console.WriteLine("Error invalid input");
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

        public static string EmptyFilter (int filter)
        {
            if (filter < 0)
            {
                return "";
            }
            else
            {
                return filter.ToString();
            }
        }

        public static void Configure()
        {
            Configurations defaults = Configurations.Current;
            int userChoice;
            
            /*if (!File.Exists("config.json"))
            {
                string fileName = "config.json";
                JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(defaults, options);
                File.WriteAllText(fileName, jsonString);
                return;
            }*/
            // Code moved to line 174  

            while (true)
            {
                // Error handling for incorrect inputs including anything outside the interger limit, incorrect format, Null inputs, and etc.
                try
                {

                    // Selection
                    Console.Write($"==============================================" +
                                $"\n\tSYSLOG SERVER REMOTE STORE CONFIG" +
                                $"\n==============================================" +
                                $"\nCurrent Target: {Configurations.Current.IpAddress}:{Configurations.Current.Port}" +
                                $"\n----------------------------------------------" +
                                $"\n1. IP Address" +
                                $"\n2. Port" +
                                $"\n3. Error Console Colours" +
                                $"\n4. Return To Main Menu" +
                                $"\n5. Filter by IP Address" +
                                $"\n6. Filter by Severity" +
                                $"\n==============================================" +
                                $"\nInput: ");
                    userChoice = Convert.ToInt16(Console.ReadLine());
                    Console.Clear();
                    switch (userChoice)
                    {
                        case 1:
                            IPAddressChanger();
                            Console.Clear();
                            break;
                        case 2:
                            PortChanger();
                            Console.Clear();
                            break;
                        case 3:
                            ErrorConsoleColours();
                            Console.Clear();
                            break;
                        case 4:
                            return;
                        case 5:
                            IPfilter();
                            Console.Clear();
                            break;
                        case 6:
                            SeverityLevelFilter();
                            Console.Clear();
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

        public static void Configure(bool newInstance)
        {
            Configurations defaults = new Configurations();

            if (!File.Exists(defaults.fileName))
            {
                string fileName = defaults.fileName;
                JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(defaults, options);
                File.WriteAllText(fileName, jsonString);
                return;
            }
            else
            {
                string fileName = defaults.fileName;
                string jsonString = File.ReadAllText(fileName);
                defaults = JsonSerializer.Deserialize<Configurations>(jsonString)!;
            }
            return;
        }
    }
}
