using MauiAppBugs.Pages;

namespace MauiAppBugs
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("crashui", typeof(CrashUIPage));
            Routing.RegisterRoute("uifreeze", typeof(UIFreezePage));
            Routing.RegisterRoute("racecondition", typeof(RaceConditionPage));
            Routing.RegisterRoute("eventleakbug", typeof(EventLeakBugPage));
            Routing.RegisterRoute("eventleakfix", typeof(EventLeakFixPage));
            Routing.RegisterRoute("timerleakbug", typeof(TimerLeakBugPage));
            Routing.RegisterRoute("timerleakfix", typeof(TimerLeakFixPage));
            Routing.RegisterRoute("singletonleakbug", typeof(SingletonLeakBugPage));
            Routing.RegisterRoute("singletonleakfix", typeof(SingletonLeakFixPage));
        }
    }
}
