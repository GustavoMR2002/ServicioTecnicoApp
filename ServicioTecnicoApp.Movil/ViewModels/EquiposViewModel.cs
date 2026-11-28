using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServicioTecnicoApp.Dominio;
using ServicioTecnicoApp.Movil.Services;
namespace ServicioTecnicoApp.Movil.ViewModels;
public partial class EquiposViewModel : BaseViewModel
{
    private readonly ApiService api;
    private int id;
    [ObservableProperty] private List<EquipoDto> equipos = [];
    [ObservableProperty] private List<ClienteDto> clientes = [];
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private ClienteDto? cliente;
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private string tipo = "";
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private string marca = "";
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private string modelo = "";
    [ObservableProperty] private string serie = "";
    [ObservableProperty] private string tituloFormulario = "Nuevo equipo";
    public bool ListaVacia => Equipos.Count == 0;
    public EquiposViewModel(ApiService api, Sesion sesion, Navegacion nav) : base(sesion, nav) { this.api = api; }
    partial void OnEquiposChanged(List<EquipoDto> value) => OnPropertyChanged(nameof(ListaVacia));
    protected override void ActualizarComandos() => GuardarCommand.NotifyCanExecuteChanged();
    private bool PuedeGuardar() => Libre && EsAdministrador && Cliente is not null && ReglasOrden.TextoValido(Tipo, 2, 100)
        && ReglasOrden.TextoValido(Marca, 2, 100) && ReglasOrden.TextoValido(Modelo, 1, 100);
    [RelayCommand] private Task CargarAsync() => EjecutarAsync(async () =>
    { Clientes = await api.GetAsync<List<ClienteDto>>("api/clientes"); await RefrescarAsync(); });
    private async Task RefrescarAsync() => Equipos = await api.GetAsync<List<EquipoDto>>("api/equipos");
    [RelayCommand] private void Nuevo() { id = 0; Cliente = null; Tipo = ""; Marca = ""; Modelo = ""; Serie = ""; TituloFormulario = "Nuevo equipo"; }
    [RelayCommand] private void Editar(EquipoDto equipo)
    {
        id = equipo.Id; Cliente = Clientes.FirstOrDefault(x => x.Id == equipo.ClienteId);
        Tipo = equipo.Tipo; Marca = equipo.Marca; Modelo = equipo.Modelo; Serie = equipo.Serie;
        TituloFormulario = $"Editar equipo #{id}";
    }
    [RelayCommand(CanExecute = nameof(PuedeGuardar))] private Task GuardarAsync() => EjecutarAsync(async () =>
    {
        if (Cliente is null) return;
        var dato = new EquipoSolicitud(Cliente.Id, Tipo, Marca, Modelo, Serie);
        if (id == 0) await api.PostAsync<JsonElement>("api/equipos", dato);
        else await api.PutAsync<JsonElement>($"api/equipos/{id}", dato);
        Nuevo(); await RefrescarAsync(); Mensaje = "Equipo guardado.";
    });
    [RelayCommand] private Task EliminarAsync(EquipoDto equipo) => EjecutarAsync(async () =>
    {
        if (!await Nav.ConfirmarAsync("¿Eliminar el equipo? Solo se permite si no tiene órdenes.")) return;
        await api.DeleteAsync($"api/equipos/{equipo.Id}");
        if (id == equipo.Id) Nuevo(); await RefrescarAsync(); Mensaje = "Equipo eliminado.";
    });
}
