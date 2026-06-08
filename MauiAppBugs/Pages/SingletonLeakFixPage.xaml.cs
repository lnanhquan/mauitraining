using MauiAppBugs.Services;
using System.Diagnostics;

namespace MauiAppBugs.Pages;

public partial class SingletonLeakFixPage : ContentPage
{
	public SingletonLeakFixPage()
	{
		InitializeComponent();

        SingletonService.Instance.MessageReceived += OnMessageReceived;

        Debug.WriteLine("SUBSCRIBED TO SingletonService");
    }

    private void OnMessageReceived(string message)
    {
        StatusLabel.Text = message;
    }

    private void SendMessage_Clicked(object sender, EventArgs e)
    {
        SingletonService.Instance.SendMessage("Hello World!");
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Unsubscribe from event
        SingletonService.Instance.MessageReceived -= OnMessageReceived;
        Debug.WriteLine("UNSUBSCRIBE FROM SingletonService");
    }

    ~SingletonLeakFixPage()
    {
        System.Diagnostics.Debug.WriteLine("SingletonLeakFixPage FINALIZED (GC COLLECTED)");
    }
}