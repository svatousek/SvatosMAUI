namespace SvatosMAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // OTEVŘÍT MENU
    private async void OpenMenu(object sender, EventArgs e)
    {
        Overlay.IsVisible = true;
        await Drawer.TranslateTo(0, 0, 200);
    }

    // ZAVŘÍT MENU
    private async void CloseMenu(object sender, EventArgs e)
    {
        await Drawer.TranslateTo(-220, 0, 200);
        Overlay.IsVisible = false;
    }

    // ZMĚNA OBSAHU
    private void Page1(object sender, EventArgs e) => ChangePage("Stránka 1");
    private void Page2(object sender, EventArgs e) => ChangePage("Stránka 2");
    private void Page3(object sender, EventArgs e) => ChangePage("Stránka 3");
    private void Page4(object sender, EventArgs e) => ChangePage("Stránka 4");
    private void Page5(object sender, EventArgs e) => ChangePage("Stránka 5");
    private void Page6(object sender, EventArgs e) => ChangePage("Stránka 6");

    private async void ChangePage(string text)
    {
        ContentLabel.Text = text;

        await Drawer.TranslateTo(-220, 0, 150);
        Overlay.IsVisible = false;
    }
}