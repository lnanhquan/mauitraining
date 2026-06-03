namespace MauiAppBugs.Pages;

public partial class CrashUIPage : ContentPage
{
    int counter = 0;

    public CrashUIPage()
	{
		InitializeComponent();
	}

    private void IncreaseBugBtn_Clicked(object sender, EventArgs e)
    {
        // Using background thread
        Task.Run(() =>
        {
            counter++;
            CounterLabel.Text = counter.ToString();
        });
    }

    private void IncreaseBtn_Clicked(object sender, EventArgs e)
    {
        // Using UI thread
        counter++;
        CounterLabel.Text = counter.ToString();
    }

    private void DecreaseBtn_Clicked(object sender, EventArgs e)
    {
        counter--;
        CounterLabel.Text = counter.ToString();
    }
}