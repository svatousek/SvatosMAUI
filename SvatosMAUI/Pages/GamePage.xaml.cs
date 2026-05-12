namespace SvatosMAUI.Pages;

public partial class GamePage : ContentPage
{
    int count = 0;
    Random rnd = new Random();

    public GamePage()
    {
        InitializeComponent();
    }

    private async void OnGameClicked(object sender, EventArgs e)
    {
        count++;

        ScoreLabel.Text = $"Skóre: {count}";

        if (count == 69)
        {
            await DisplayAlert("Nice.", "Právì jsi dosáhl legendárního èísla. Respekt +100.", "OK");
        }
        else if (count == 67)
        {
            ScoreLabel.Text = "SIX-SEVEN! (Cringe meme vložka)";
            ScoreLabel.TextColor = Colors.LimeGreen;
        }
        else if (count == 100)
        {
            await DisplayAlert("Gamer Moment", "Mìl bys jít ven a dotknout se trávy (touch grass).", "Pùjdu");
        }


        if (rnd.Next(0, 10) == 1)
        {
            var btn = (Button)sender;

            btn.TranslationX = rnd.Next(-100, 100);
            btn.TranslationY = rnd.Next(-50, 50);
            btn.Rotation = rnd.Next(-20, 20);

            await Task.Delay(500);
            btn.TranslationX = 0;
            btn.TranslationY = 0;
            btn.Rotation = 0;
        }

        if (rnd.Next(0, 20) == 5)
        {
            string originalText = ScoreLabel.Text;
            ScoreLabel.Text = "SKÓRE: Error 404";
            ScoreLabel.FontSize = 50;

            await Task.Delay(800);

            ScoreLabel.Text = originalText;
            ScoreLabel.FontSize = 32;
        }

        if (rnd.Next(0, 20) == 7)
        {
            var btn = (Button)sender;
            btn.Scale = 2.5;
            await Task.Delay(300);
            btn.Scale = 1.0;
        }

        if (count == 1000)
        {
            await DisplayAlert("Legendární status", "Dosáhl jsi 1000. Jsi oficiálnì král klikání.", "Konec hry");
            count = 0;
            ScoreLabel.Text = "Klikni na tlaèítko!";
        }
    }
}