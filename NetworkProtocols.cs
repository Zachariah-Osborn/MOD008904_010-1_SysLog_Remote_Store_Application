using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SysLog_Remote_Store_Application
{
    internal abstract class NetworkProtocols
    {
        protected string networkIPAddress;

        protected int networkPort;

        protected NetworkProtocols(string networkIPAddress, int networkPort)
        {
            Configurations defaults = new Configurations();
            this.networkIPAddress = defaults.IpAddress;
            this.networkPort = defaults.Port;
        }

        public abstract string NetworkListener(string networkIPAddress, int networkPort);
    }
}
