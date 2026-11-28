# Servicio Técnico App

Aplicación de un taller para registrar clientes y equipos, asignar órdenes y dar seguimiento a reparaciones.

## Abrir

Visual Studio 2026, .NET 10 y carga de trabajo .NET MAUI. Abrir `ServicioTecnicoApp.slnx`.
La solución contiene **Movil**, **Api** y **Dominio**. Dominio comparte contratos y reglas; no es otra aplicación.
Android y Windows son las plataformas incluidas. No requiere servicios de Apple.

Empieza por [INICIO.md](docs/INICIO.md). No hay contraseñas dentro del código. Antes de ejecutar la API hay que configurar PostgreSQL y los secretos.

## Alcance

- Administrador: CRUD de clientes, equipos y órdenes pendientes; asignación; seguimiento y cancelación.
- Técnico: consulta únicamente sus órdenes y registra reparación, diagnóstico y solución.
- Estados: Pendiente, EnReparacion, Finalizada, Cancelada.
- API ASP.NET Core, PostgreSQL, EF Core, JWT y BCrypt.
- MAUI con MVVM, SQLite para copia de consulta, token en SecureStorage y último usuario en Preferences.
- Copia local sin edición ni cola de sincronización. No se reclama el bonus offline.
- Icono y splash propios; búsqueda, filtros, carga, mensajes y reintento.

## Documentación

- [Abrir y configurar](docs/INICIO.md)
- [Publicar en GitHub y desplegar](docs/GITHUB_Y_NUBE.md)
- [Arquitectura, reglas y contrato](docs/ARQUITECTURA.md)
- [Pruebas y defensa](docs/PRUEBAS_Y_DEFENSA.md)
- [Estado de verificación](docs/VERIFICACION.md)

El registro de usuarios desde la app, recuperación de contraseña, cobros, inventario, archivos adjuntos y sincronización de escrituras quedan fuera del alcance. Las cuentas iniciales se crean con contraseñas configuradas por el responsable del despliegue.
