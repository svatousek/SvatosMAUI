namespace SvatosMAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnExploreClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Průvodce", "Vysuňte menu vlevo nahoře (hamburger ikona) a prozkoumejte všechny moduly!", "Jasně!");
    }
}