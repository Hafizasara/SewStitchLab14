using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SewStitchLab14
{
    internal class NotificationFactory
    {
        public static INotification Create(string channel)
        {
            switch (channel.ToLower())
            {
                case "email":
                    return new EmailNotification();
                case "sms":
                    return new SmsNotfication();
                default:
                    throw new ArgumentException("Invalid notification channel: " + channel);
            }
        }
    }
}

