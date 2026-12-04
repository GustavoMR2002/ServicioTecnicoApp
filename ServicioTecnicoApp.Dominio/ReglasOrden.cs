namespace ServicioTecnicoApp.Dominio;

public static class ReglasOrden
{
    public static string Nombre(EstadoOrden estado) => estado switch
    {
        EstadoOrden.EnReparacion => "En reparación",
        _ => estado.ToString()
    };

    public static bool TextoValido(string? texto, int minimo = 3, int maximo = 1000)
        => !string.IsNullOrWhiteSpace(texto) && texto.Trim().Length >= minimo && texto.Trim().Length <= maximo;

    // ValidarAvance
    public static string? ValidarAvance(EstadoOrden actual, AvanceSolicitud cambio, bool administrador)
    {
        if (!Enum.IsDefined(cambio.Estado)) return "Estado no válido.";
        if (actual is EstadoOrden.Finalizada or EstadoOrden.Cancelada)
            return "La orden está cerrada y solo se puede consultar.";
        if ((cambio.Diagnostico?.Length ?? 0) > 1000 || (cambio.Solucion?.Length ?? 0) > 1000)
            return "El diagnóstico y la solución admiten hasta 1000 caracteres.";
        if (cambio.Estado == EstadoOrden.Cancelada)
        {
            if (!administrador) return "Solo el administrador puede cancelar una orden.";
            return TextoValido(cambio.MotivoCancelacion, 10)
                ? null : "Escribe un motivo de cancelación de 10 a 1000 caracteres.";
        }
        if (actual == EstadoOrden.Pendiente && cambio.Estado == EstadoOrden.EnReparacion)
            return null;
        if (actual == EstadoOrden.EnReparacion && cambio.Estado == EstadoOrden.EnReparacion)
            return null;
        if (actual == EstadoOrden.EnReparacion && cambio.Estado == EstadoOrden.Finalizada)
            return TextoValido(cambio.Diagnostico, 10) && TextoValido(cambio.Solucion, 10)
                ? null : "El diagnóstico y la solución requieren al menos 10 caracteres.";
        return "Ese cambio de estado no está permitido.";
    }
}
