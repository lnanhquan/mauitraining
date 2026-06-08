using MauiAppBugs.Services;

namespace MauiAppBugs.Pages;

public partial class EventLeakFixPage : ContentPage
{
    private readonly EventService _eventService;

    public EventLeakFixPage()
	{
		InitializeComponent();

        _eventService = App.Services.GetRequiredService<EventService>();

        _eventService.DataUpdated += OnDataUpdated;

        LogLabel.Text = "PAGE CREATED + SUBSCRIBED";

        System.Diagnostics.Debug.WriteLine("PAGE CREATED + SUBSCRIBED");
    }

    private void OnDataUpdated(object? sender, EventArgs e)
    {
        LogLabel.Text = "EVENT TRIGGERED";
        System.Diagnostics.Debug.WriteLine("EVENT TRIGGERED");
    }

    private void OnRaiseClicked(object sender, EventArgs e)
    {
        _eventService.RaiseEvent();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Unsubcribe from event
        _eventService.DataUpdated -= OnDataUpdated;

        System.Diagnostics.Debug.WriteLine("UNSUBSCRIBED FROM EVENT");
    }

    ~EventLeakFixPage()
    {
        System.Diagnostics.Debug.WriteLine("EventLeakFixPage FINALIZED (GC COLLECTED)");
    }
}