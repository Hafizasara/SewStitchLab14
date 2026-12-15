using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SewStitchLab14
{
    internal class EmailNotification : INotification
    {
        public void send(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }
}


