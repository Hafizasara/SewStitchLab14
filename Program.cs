using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SewStitchLab14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Client asks the factory for a an object without 'new' directly 
            INotification notifier = NotificationFactory.Create("email");
            notifier.send("Hello, your order has shipped!");
            // Output: Email sent
        }
    }
}


