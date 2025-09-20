using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Zennolab.CapMonsterCloud;
using Zennolab.CapMonsterCloud.Requests;

namespace CapmonsterCloud
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SolveCaptcha().GetAwaiter().GetResult();
        }

        
    }
}
