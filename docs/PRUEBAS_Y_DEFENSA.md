# Pruebas y defensa

Usa datos ficticios. Prueba primero la API y después la app.

| Prueba | Resultado esperado |
|---|---|
| Salud | 200 con estado ok |
| GET órdenes sin token | 401 |
| Login incorrecto | 401, mensaje entendible |
| Técnico 1 consulta listado | Solo sus órdenes |
| Técnico 1 pide ID del técnico 2 | 404 |
| Técnico intenta crear orden o leer catálogo completo | 403 |
| Cambiar un query usuario_id o tecnicoId | No altera el filtro del token |
| Admin crea cliente, equipo y orden | Registros persistidos y visibles |
| Editar cliente/equipo/orden pendiente | Cambios conservados al recargar |
| Eliminar orden pendiente | Desaparece del servidor y listado |
| Eliminar equipo con orden | 409, no se pierde información |
| Falla o motivo demasiado corto | Botón inválido deshabilitado; servidor rechaza petición directa |
| Finalizar sin diagnóstico/solución | No permitido |
| Finalizar correctamente | Queda solo consulta |
| Repetir actualización con versión anterior | 409 |
| Dos toques al guardar | Una operación en curso y botones bloqueados |
| API desconectada | Mensaje y reintento, sin afirmar que se guardó |
| Sin red después de cargar órdenes | Copia local rotulada, sin edición |
| Cerrar sesión y cambiar usuario | Sin datos del usuario anterior |
| Cerrar/reabrir app | Último usuario propuesto; requiere contraseña |
| Reiniciar API | Datos permanecen en PostgreSQL |
| Girar teléfono | Toda la página es desplazable |
| Windows y Android con mismo usuario | Tras actualizar, ambos muestran datos centrales |

## Flujo breve para el video

Login admin → crear o mostrar cliente/equipo → crear orden → editar falla → cerrar sesión → login técnico → iniciar reparación → guardar diagnóstico y solución → finalizar → mostrar bloqueo. Mostrar también una eliminación de orden pendiente y el filtro. Prepara los datos antes para no consumir el video escribiendo.
Graba el video cuando la integración esté comprobada. La guía recomienda unos dos minutos como respaldo; no sustituye la defensa.

## Dónde explicar cada cosa

- CanExecute y ActivityIndicator: ViewModels/DetalleViewModel.cs y Pages/DetallePage.xaml.
- Reglas y longitud: Dominio/ReglasOrden.cs.
- Quién puede ver qué: Api/Endpoints/Ordenes.cs, método Visibles.
- Firma y lectura del JWT: Api/Endpoints/Autenticacion.cs y Api/Program.cs.
- HTTP, errores y token: Movil/Services/ApiService.cs.
- Copia SQLite: Movil/Services/CacheLocal.cs y OrdenesViewModel.cs.
- Relaciones de tablas: Api/Datos/TallerContext.cs.
- Navegación: Movil/Services/Navegacion.cs.

Practica cambiar el mínimo de caracteres, agregar un filtro y explicar por qué ocultar un botón no sustituye la autorización del servidor.
