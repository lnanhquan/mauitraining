namespace MauiAppBugs.Pages;

public partial class UIFreezePage : ContentPage
{
	public UIFreezePage()
	{
		InitializeComponent();
	}

    private void RunBug_Clicked(object sender, EventArgs e)
    {
        StatusLabel.Text = "Processing...";

        long sum = 0;

        // Loop in UI thread
        for (long i = 0; i < 5_000_000_000; i++)
        {
            sum += i;
        }

        StatusLabel.Text = $"Done: {sum}";
    }

    // Using async/await
    private async void Run_Clicked(object sender, EventArgs e)
    {
        StatusLabel.Text = "Processing...";

        // Loop in background thread
        long sum = await Task.Run(() =>
        {
            long result = 0;

            for (long i = 0; i < 5_000_000_000; i++)
            {
                result += i;
            }

            return result;
        });

        StatusLabel.Text = $"Done: {sum}";
    }
}