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
    }

}
