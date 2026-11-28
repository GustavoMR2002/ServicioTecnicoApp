using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using ServicioTecnicoApp.Movil.Services;
namespace ServicioTecnicoApp.Movil.ViewModels;
public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(Libre))] private bool ocupado;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HayMensaje))] private string mensaje = "";
    public bool Libre => !Ocupado;
    public bool HayMensaje => !string.IsNullOrWhiteSpace(Mensaje);
    protected readonly Sesion Sesion;
    protected readonly Navegacion Nav;
    protected BaseViewModel(Sesion sesion, Navegacion nav) { Sesion = sesion; Nav = nav; }
    public bool EsAdministrador => Sesion.EsAdministrador;
    partial void OnOcupadoChanged(bool value) => ActualizarComandos();
    protected virtual void ActualizarComandos() { }
    protected async Task EjecutarAsync(Func<Task> accion)
    {
        if (Ocupado) return;
        try { Ocupado = true; Mensaje = ""; await accion(); }
        catch (ApiException ex)
        {
            Mensaje = ex.Message;
            if (ex.Codigo == HttpStatusCode.Unauthorized && Sesion.Usuario is not null) { Sesion.Cerrar(); Nav.Login(); }
        }
        catch (HttpRequestException) { Mensaje = "No se pudo conectar al servidor. Revisa la conexión y reintenta."; }
        catch (TaskCanceledException) { Mensaje = "Se agotó el tiempo de espera. El servidor puede estar iniciando; reintenta."; }
        catch (Exception ex) { Mensaje = $"No se pudo completar la operación: {ex.Message}"; }
        finally { Ocupado = false; }
    }
}
