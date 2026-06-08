using MauiAppBugs.Services;
using System.Diagnostics;

namespace MauiAppBugs.Pages;

public partial class SingletonLeakBugPage : ContentPage
{
	public SingletonLeakBugPage()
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
        // Did not unsubscribe to event
        Debug.WriteLine("DID NOT UNSUBSCRIBE FROM SingletonService");
    }

    ~SingletonLeakBugPage()
    {
        System.Diagnostics.Debug.WriteLine("SingletonLeakBugPage FINALIZED (GC COLLECTED)");
    }
}