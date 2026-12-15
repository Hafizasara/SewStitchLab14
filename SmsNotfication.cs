using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SewStitchLab14
{
    internal class SmsNotfication : INotification
    {
        public void send(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }
}
