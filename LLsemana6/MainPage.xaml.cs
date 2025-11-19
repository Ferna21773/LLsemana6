using LLsemana6.Models;
using LLsemana6.Services;
//Luis LLumiquinga
namespace LLsemana6;

public partial class MainPage : ContentPage
{
    private readonly EstudianteApiService _apiService;

    public List<Estudiante> Estudiantes { get; set; } = new();

    // 👇 Constructor SIN parámetros (el que MAUI necesita)
    public MainPage()
    {
        InitializeComponent();

        _apiService = new EstudianteApiService();   // creamos el servicio aquí

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarEstudiantesAsync();
    }

     private async Task CargarEstudiantesAsync()
    {
        try
        {
            var lista = await _apiService.GetEstudiantesAsync();
            Estudiantes = lista;
            EstudiantesCollection.ItemsSource = Estudiantes;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo cargar la lista: {ex.Message}", "OK");
        }
    }
}
