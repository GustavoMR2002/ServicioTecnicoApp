using ServicioTecnicoApp.Movil.ViewModels;
namespace ServicioTecnicoApp.Movil.Pages;
public partial class EquiposPage : ContentPage
{
    private readonly EquiposViewModel modelo;
    public EquiposPage(EquiposViewModel modelo) { InitializeComponent(); this.modelo = modelo; BindingContext = modelo; }
    
    protected override async void OnAppearing() { base.OnAppearing(); await modelo.CargarCommand.ExecuteAsync(null); }
}
