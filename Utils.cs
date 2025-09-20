using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zennolab.CapMonsterCloud;
using Zennolab.CapMonsterCloud.Requests;

namespace CapmonsterCloud
{
    public static class Utils
    {
        /// <summary>
        /// Prepares and returns a ProxyContainer object based on the provided proxy string.
        /// </summary>
        /// <param name="proxy">proxy format: type://login:password@ip:port</param>
        /// <returns></returns>
        public static ProxyContainer ProxyHandler(string proxy)
        {
            if (string.IsNullOrEmpty(proxy))
                return null;

            string[] proxyParts = proxy.Split('@');
            string[] credentials = proxyParts.Length == 2 ? proxyParts[0].Split(':') : Array.Empty<string>();
            string[] addressParts = proxyParts.Length == 2 ? proxyParts[1].Split(':') : proxyParts[0].Split(':');
            string ip = addressParts[0];
            int port = int.Parse(addressParts[1]);
            ProxyType proxyType = credentials.Length == 3 && credentials[0].ToLower() == "socks5" ? ProxyType.Socks5 : ProxyType.Http;
            string login = credentials.Length == 2 ? credentials[0] : null;
            string password = credentials.Length == 2 ? credentials[1] : null;

            var proxyContainer = new ProxyContainer(ip, port, proxyType, login, password);

            return proxyContainer;
        }
    }
}
