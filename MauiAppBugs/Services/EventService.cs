using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppBugs.Services
{
    public class EventService
    {
        public event EventHandler? DataUpdated;

        public void RaiseEvent()
        {
            DataUpdated?.Invoke(this, EventArgs.Empty);
        }
    }
}
