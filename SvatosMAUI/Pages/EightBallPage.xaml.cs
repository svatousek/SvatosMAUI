namespace SvatosMAUI.Pages;

public partial class EightBallPage : ContentPage
{
	public EightBallPage()
	{
		InitializeComponent();
	}

    string[] odpovedi = { "Ano", "Ne", "Možná", "Zeptej se pozdìji", "Rozhodnì!" };
    private void OnBallClicked(object sender, EventArgs e)
    {
        AnswerLabel.Text = odpovedi[new Random().Next(odpovedi.Length)];
    }

}