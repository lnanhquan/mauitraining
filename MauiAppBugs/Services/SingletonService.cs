using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppBugs.Services
{
    public class SingletonService
    {
        public static SingletonService Instance { get; } = new SingletonService();

        public event Action<string>? MessageReceived;

        public void SendMessage(string message)
        {
            MessageReceived?.Invoke(message);
        }
    }
}
