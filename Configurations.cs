using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Xml.Schema;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Net.WebSockets;

namespace SysLog_Remote_Store_Application
{
    internal class Configurations
    {
        private string fileName = "config.json";
        private string[] severityName = ["Emergency", "Alert", "Critical", "Error", "Warning", "Notice", "Information", "Debug"];
        private int[] severityColour = [12, 12, 12, 6, 14, 9, 7]; // Range: 0 - 15
        private string ipAddress = "127.0.0.1";
        private int port = 514;

        public string IPAddress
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

        public Configurations()
        {
        }
        private Configurations(string fileNames)
        {
            this.fileName = fileNames;
        }

        public void ConsoleColours(int code, string consoleWrite)
        {
            Console.ForegroundColor = (ConsoleColor)code;
            Console.WriteLine();
        }

        private static void ErrorConsoleColours()
        {
            
            bool looping = true;
            string[] severityName = ["Emergency", "Alert", "Critcal", "Error", "Warning", "Notice", "Information", "Debug"];

            while (looping)
            {
                try
                {
                    for (int i = 0; i < 7; i++)
                    {
                                                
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
        
        public static void Configure()
        {
            Configurations defaults = new Configurations();
            int userChoice;
            
            if (!File.Exists("config.json"))
            {
                string fileName = "config.json";
                JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(defaults, options);
                File.WriteAllText(fileName, jsonString);
            }
            

            while (true)
            {
                // Error handling for incorrect inputs including anything outside the interger limit, incorrect format, Null inputs, and etc.
                try
                {

                    // Selection
                    Console.Write($"==============================================" +
                                $"\n\tSYSLOG SERVER REMOTE STORE CONFIG" +
                                $"\n==============================================" +
                                $"\nCurrent Target: {null}" +
                                $"\n----------------------------------------------" +
                                $"\n1. IP Address" +
                                $"\n2. Port" +
                                $"\n3. Error Console Colours" +
                                $"\n4. Return To Main Menu" +
                                $"\n==============================================" +
                                $"\nInput: ");
                    userChoice = Convert.ToInt16(Console.ReadLine());
                    Console.Clear();
                    switch (userChoice)
                    {
                        case 1:
                            break;
                        case 2:
                            break;
                        case 3:
                            ErrorConsoleColours();
                            break;
                        case 4:
                            return;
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
