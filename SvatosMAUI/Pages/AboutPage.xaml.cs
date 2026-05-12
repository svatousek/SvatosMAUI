namespace SvatosMAUI.Pages;

public partial class AboutPage : ContentPage
{
    public AboutPage() => InitializeComponent();

    private async void OnCornClicked(object sender, EventArgs e)
    {
        await Launcher.Default.OpenAsync("https://cornhub.website/");
    }
}