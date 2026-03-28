namespace Aula05TipCalculator;

public partial class SobrePage : ContentPage
{
	public SobrePage()
        {
            InitializeComponent();
        }

        private async void OnGithubButtonClicked(object sender, EventArgs e)
        {
            // Substitua pelo seu link real
            string url = "https://github.com/DjMalaquias";

            await Launcher.Default.OpenAsync(url);
        }
    }
