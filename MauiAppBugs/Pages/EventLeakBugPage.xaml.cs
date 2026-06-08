using MauiAppBugs.Services;
using System.Diagnostics;

namespace MauiAppBugs.Pages;

public partial class EventLeakBugPage : ContentPage
{
    private readonly EventService _eventService;

    public EventLeakBugPage()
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
        // Did not unsubcribe from event
        Debug.WriteLine("DID NOT UNSUBSCRIBE FROM EVENT");
    }

    ~EventLeakBugPage()
    {
        System.Diagnostics.Debug.WriteLine("EventLeakBugPage FINALIZED (GC COLLECTED)");
    }
}