namespace SvatosMAUI.Pages;

public partial class JokePage : ContentPage
{
    List<string> vtipy = new List<string>
    {
        "Víte, proè programátoøi nemají rádi pøírodu? Moc bugù.",
        "Pøijde trpaslík do kníhovny a ptá se: \"Máte nìco o diskriminaci trpaslíkù?\"\r\n- \"Ano máme, támhle v regálu úplnì nahoøe...\"",
        "Kolik programátorù je potøeba k výmìnì žárovky? Žádný, je to hardwarový problém.",
        "Motorkáø se dostane do pekla a najednou se potká s Hitlerem.\r\nHitler se ptá: \"Jak ses sem dostal mladej?\"\r\nMotorkáø: \"Stejnì jako ty! Mooooc plynu!\"",
        "Manželka øíká programátorovi: 'Skoè do obchodu pro rohlíky a když budou mít vejce, kup jich deset.' Programátor pøinese deset rohlíkù.",
        "Doktor: \"Jste zdravý jako ryba!\"\r\nPacient:\"Díky Bohu!!!\"\r\nDoktor: \"Jako ryba s rakovinou...\"\r\n",
        "Co nejlépe odstraní žvýkaèku z vlasù?\r\n.\r\n.\r\n.\r\nLeukémie!",
        "Židé jsou nejlepší fandové. A víte proè?\r\nProtože jdou z vlaku rovnou do kotle.",
        "Software je jako katedrála. Nejdøív ji stavíme a pak se za ni modlíme.",
        "Koukám v TV na paraolympiádu... a nikde ani noha! :-)\r\n",
        "Pøijde ženská k doktorovi, že jí strašnì bolí bøicho.\r\nDoktor ji tedy dùkladnì prohlédne a pak jí povídá:\r\n- \"No tak myslím, že za pár mìsícù mùžete kupovat pleny\"\r\nŽenská úplnì nadšená: \"Já jsem tìhotná?\"\r\n- \"Nééé, máte rakovinu støev",
        "Víte co dostanete, když rozøežete holku motorovou pilou?\r\n.\r\n.\r\n.\r\nErekci! :-)",
        "\"Proè jsi tak smutný?\"\r\n- \"Ále, zemøela mi žena\"\r\n\"A proè jsi tak poškrábaný?\"\r\n- \"Bránila se...\" :-)",
        "Když vám pøi sexu umøe prostitutka...\r\n... máte další hodinu zdarma! :-)"
    };

    public JokePage()
    {
        InitializeComponent();
    }

    private void OnNextJokeClicked(object sender, EventArgs e)
    {
        var random = new Random();
        int index = random.Next(vtipy.Count);

        JokeLabel.Text = vtipy[index];
    }
}