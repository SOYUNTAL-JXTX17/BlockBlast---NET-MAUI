namespace BlockBlast_V2.INTERFAZ;

public partial class Menu : ContentPage
{
	public Menu()
	{
		InitializeComponent();
	}

    private async void OnStartButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new IntPartida());
    }

    private async void OnSettingsButtonClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Ajustes", "Abriendo ajustes...", "OK");
    }

    private async void OnExitButtonClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Exit", "Saliendo del juego...", "OK");
        Application.Current?.Quit(); 
    }
}