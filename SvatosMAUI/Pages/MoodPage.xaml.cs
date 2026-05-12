namespace SvatosMAUI.Pages;

public partial class MoodPage : ContentPage
{
    public MoodPage() => InitializeComponent();

    private void OnMoodClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        string mood = btn.Text;

        switch (mood)
        {
            case "😇":
                ResultLabel.Text = "Dnes máte skvělou náladu! Ideální čas na jedničky.";
                GradeLabel.Text = "1";
                break;
            case "😐":
                ResultLabel.Text = "Průměrný den. Neurazí, nenadchne. Dáme dvojku?";
                GradeLabel.Text = "2";
                break;
            case "🤯":
                ResultLabel.Text = "Pozor! Systém přetížen. Raději nic nezkoušejte.";
                GradeLabel.Text = "4-";
                break;
        }
    }
}