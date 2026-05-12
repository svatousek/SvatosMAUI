namespace SvatosMAUI.Pages;

public partial class NotePage : ContentPage
{
    public NotePage()
    {
        InitializeComponent();
        VstupniPole.Text = Preferences.Default.Get("moje_data", "");
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        Preferences.Default.Set("moje_data", VstupniPole.Text);
        DisplayAlert("Info", "Poznámka uložena!", "OK");
    }
}