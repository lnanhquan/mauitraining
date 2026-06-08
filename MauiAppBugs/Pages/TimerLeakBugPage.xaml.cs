using System.Diagnostics;

namespace MauiAppBugs.Pages;

public partial class TimerLeakBugPage : ContentPage
{
    private Timer? _timer;
    private int _count;

    public TimerLeakBugPage()
	{
		InitializeComponent();

        _timer = new Timer(_ =>
        {
            _count++;

            Debug.WriteLine($"[BAD TIMER] Tick {_count}");

            MainThread.BeginInvokeOnMainThread(() =>
            {
                StatusLabel.Text = $"BAD Timer Tick: {_count}";
            });

        }, null, 0, 1000);
    }

    protected override void OnDisappearing()
    {
        // Did not dispose timer
        Debug.WriteLine("DID NOT DISPOSE TIMER");
    }
}