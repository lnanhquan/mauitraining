namespace MauiAppBugs.Pages;

public partial class RaceConditionPage : ContentPage
{
    private int counter = 0;

    public RaceConditionPage()
	{
		InitializeComponent();
	}

    // Multiple tasks updating counter
    private async void RunBug_Clicked(object sender, EventArgs e)
    {
        counter = 0;

        var tasks = new List<Task>();

        for (int i = 0; i < 100; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (int j = 0; j < 1000; j++)
                {
                    counter++;
                }
            }));
        }

        await Task.WhenAll(tasks);

        ResultLabel.Text = counter.ToString();
    }

    // Using interlocked
    private async void Run_Clicked(object sender, EventArgs e)
    {
        counter = 0;

        var tasks = new List<Task>();

        for (int i = 0; i < 100; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (int j = 0; j < 1000; j++)
                {
                    Interlocked.Increment(ref counter);
                }
            }));
        }

        await Task.WhenAll(tasks);

        ResultLabel.Text = counter.ToString();
    }
}