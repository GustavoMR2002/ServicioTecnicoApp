using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServicioTecnicoApp.Dominio;
using ServicioTecnicoApp.Movil.Services;
namespace ServicioTecnicoApp.Movil.ViewModels;
public partial class ClientesViewModel : BaseViewModel
{
    private readonly ApiService api;
    private int id;
    [ObservableProperty] private List<ClienteDto> clientes = [];
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private string nombre = "";
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private string telefono = "";
    [ObservableProperty] private string tituloFormulario = "Nuevo cliente";
    public bool ListaVacia => Clientes.Count == 0;
    public ClientesViewModel(ApiService api, Sesion sesion, Navegacion nav) : base(sesion, nav) { this.api = api; }
    partial void OnClientesChanged(List<ClienteDto> value) => OnPropertyChanged(nameof(ListaVacia));
    protected override void ActualizarComandos() => GuardarCommand.NotifyCanExecuteChanged();
    private bool PuedeGuardar() => Libre && EsAdministrador && ReglasOrden.TextoValido(Nombre, 3, 100)
        && ReglasOrden.TextoValido(Telefono, 10, 15) && Telefono.Trim().All(char.IsAsciiDigit);
    [RelayCommand] private Task CargarAsync() => EjecutarAsync(RefrescarAsync);
    private async Task RefrescarAsync() => Clientes = await api.GetAsync<List<ClienteDto>>("api/clientes");
    [RelayCommand] private void Nuevo() { id = 0; Nombre = ""; Telefono = ""; TituloFormulario = "Nuevo cliente"; }
    [RelayCommand] private void Editar(ClienteDto cliente) { id = cliente.Id; Nombre = cliente.Nombre; Telefono = cliente.Telefono; TituloFormulario = $"Editar: {cliente.Nombre}"; }
    [RelayCommand(CanExecute = nameof(PuedeGuardar))] private Task GuardarAsync() => EjecutarAsync(async () =>
    {
        var dato = new ClienteSolicitud(Nombre, Telefono);
        if (id == 0) await api.PostAsync<ClienteDto>("api/clientes", dato);
        else await api.PutAsync<ClienteDto>($"api/clientes/{id}", dato);
        Nuevo(); await RefrescarAsync(); Mensaje = "Cliente guardado.";
    });
    [RelayCommand] private Task EliminarAsync(ClienteDto cliente) => EjecutarAsync(async () =>
    {
        if (!await Nav.ConfirmarAsync($"¿Eliminar a {cliente.Nombre}? Solo se permite si no tiene equipos.")) return;
        await api.DeleteAsync($"api/clientes/{cliente.Id}");
        if (id == cliente.Id) Nuevo(); await RefrescarAsync(); Mensaje = "Cliente eliminado.";
    });
}
