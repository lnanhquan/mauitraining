using System.Diagnostics;

namespace MauiAppBugs.Pages;

public partial class TimerLeakFixPage : ContentPage
{
    private Timer? _timer;
    private int _count;

    public TimerLeakFixPage()
	{
		InitializeComponent();

        _timer = new Timer(_ =>
        {
            _count++;

            Debug.WriteLine($"[FIXED TIMER] Tick {_count}");

            MainThread.BeginInvokeOnMainThread(() =>
            {
                StatusLabel.Text = $"FIXED Timer Tick: {_count}";
            });

        }, null, 0, 1000);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Dispose timer
        _timer?.Dispose();
        _timer = null;

        Debug.WriteLine("TIMER DISPOSED");
    }

    ~TimerLeakFixPage()
    {
        Debug.WriteLine("TimerLeakFixPage FINALIZED (GC COLLECTED)");
    }
}