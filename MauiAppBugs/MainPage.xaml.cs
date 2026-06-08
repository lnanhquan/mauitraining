namespace MauiAppBugs
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void CrashUI_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("crashui");
        }

        private async void UIFreeze_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("uifreeze");
        }

        private async void RaceCondition_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("racecondition");
        }

        private async void EventLeakBug_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("eventleakbug");
        }

        private async void EventLeakFix_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("eventleakfix");
        }

        private async void TimerLeakBug_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("timerleakbug");
        }

        private async void TimerLeakFix_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("timerleakfix");
        }

        private async void SingletonLeakBug_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("singletonleakbug");
        }

        private async void SingletonLeakFix_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("singletonleakfix");
        }

        private void ForceGC_Clicked(object sender, EventArgs e)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            System.Diagnostics.Debug.WriteLine("FORCE GC DONE");
        }
    }

}
