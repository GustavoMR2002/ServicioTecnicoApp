# Arquitectura y decisiones

## Problema
Un taller pequeño necesita identificar equipos, sus propietarios, el técnico responsable y el avance de cada reparación. La aplicación centraliza esa información y restringe las acciones según el rol.

## Estructura
- Movil/Pages: interfaz XAML y navegación de páginas.
- Movil/App.xaml: paleta de colores y estilos globales de la interfaz (ver "Interfaz y estilos").
- Movil/ViewModels: propiedades observables y comandos. No acceden directamente a PostgreSQL.
- Movil/Services/ApiService: HTTP y JSON; añade el token y distingue códigos HTTP.
- Movil/Services/CacheLocal: SQLite, una copia de consulta por servidor y usuario.
- Dominio: DTOs y ReglasOrden, compartidos por la app y la API.
- Api/Endpoints: autenticación, autorización, CRUD y cambios de estado.
- Api/Datos: entidades, contexto EF, migraciones y seed.

La app llama por HTTPS a la API. La API accede a PostgreSQL. Las credenciales de PostgreSQL nunca llegan a la app. El proyecto Dominio evita duplicar la misma regla en cliente y servidor; no contiene credenciales ni código de base de datos.

## Decisiones de diseño
Decisión    |	Motivo  |	Consecuencia
La app habla con una API y no con PostgreSQL.    |	Las credenciales de la base no viajan al teléfono y los permisos se aplican en un solo lugar.    |	Se necesita un servidor siempre disponible.
Proyecto Dominio compartido. |   La misma regla (por ejemplo, el mínimo de 10 caracteres) no se duplica en app y API.   |	Un cambio de regla afecta a ambos proyectos.
MVVM: XAML para la vista, ViewModels para la lógica. |	Se puede cambiar el aspecto sin tocar reglas, permisos ni acceso a datos.    |	Cada pantalla se conecta a su ViewModel por Binding y Command.
Autenticación con JWT de dos horas.  |	La API no guarda sesiones y cada petición lleva su identidad.   |	No hay revocación ni refresh tokens; el token expira por tiempo.
Versión en cada orden (concurrencia optimista).   |	Dos personas no se sobrescriben el estado de una orden sin enterarse.    |	La API responde 409 y el usuario debe actualizar antes de repetir.
SQLite solo como copia de consulta.  |	La app muestra la última lista si falla la conexión.    |	No hay edición offline ni sincronización de escrituras.
API desplegada en la nube (Render) con base en Neon.    |	El equipo y los teléfonos usan el mismo servidor por HTTPS, sin cable ni instalación local. |	La instancia gratuita tarda en despertar y la base de pruebas es compartida.
Estilos centralizados en App.xaml.   |	Una pantalla nueva reutiliza colores y componentes sin repetirlos.  |	Un cambio en App.xaml afecta todas las pantallas.

## Relaciones
Cliente 1 → N Equipos. Equipo 1 → N Ordenes. Usuario técnico 1 → N Ordenes. Las claves foráneas impiden borrar padres con registros relacionados. El técnico ve solo órdenes cuyo TecnicoId coincide con el claim usuario_id de su token. Los catálogos completos de clientes y equipos son exclusivos del administrador; un técnico recibe en cada orden solo los datos necesarios. El administrador puede ver todas las órdenes porque es un permiso de negocio explícito.

## Estados y reglas
Pendiente → EnReparacion → Finalizada. El administrador puede cancelar desde Pendiente o EnReparacion. Una finalizada o cancelada no se modifica. Para finalizar se requieren diagnóstico y solución de al menos 10 caracteres después de Trim; para cancelar, un motivo de al menos 10. Solo se editan los datos iniciales y se eliminan órdenes pendientes, con rol administrador. El técnico puede guardar avances mientras repara. No se permite cambiar el dueño de un equipo que ya tiene órdenes. Cada orden tiene Version. El cliente envía la versión que leyó. Si cambió, la API responde 409; EF comprueba también la versión al escribir, para cubrir dos operaciones simultáneas.

## Contrato HTTP
Los errores de validación/conflicto incluyen { "mensaje": "..." }. Fechas en UTC; la interfaz muestra hora local. Estados JSON: 0 pendiente, 1 en reparación, 2 finalizada, 3 cancelada.

Verbo / ruta    |	Acceso  |	Resultado
GET /api/salud  |	Público	|   200, estado y hora
POST /api/auth/login    |	Público, limitado por intentos  |	200 token, expiración y usuario; 401 si falla
GET /api/usuarios/tecnicos  |	Administrador   |	200 lista de id, nombre y rol
GET /api/clientes   |	Administrador   |	200 lista de clientes
POST /api/clientes  |	Administrador   |	201 cliente creado
PUT /api/clientes/{id}  |	Administrador   |	200 cliente actualizado
DELETE /api/clientes/{id}	 |   Administrador   |	204; 409 si tiene equipos
GET /api/equipos    |	Administrador   |	200 lista con propietario
POST /api/equipos   |	Administrador   |	201 objeto con id
PUT /api/equipos/{id}   |	Administrador   |	200 objeto con id
DELETE /api/equipos/{id}    |	Administrador   |	204; 409 si tiene órdenes
GET /api/ordenes    |	Usuario autenticado |	200 lista según identidad/rol
GET /api/ordenes/{id}   |	Usuario autenticado	  |  200 orden; 404 si no existe o es ajena
POST /api/ordenes   |	Administrador   |	201 orden creada
PUT /api/ordenes/{id}   |	Administrador   |	200 orden actualizada; exige Version
PUT /api/ordenes/{id}/avance    |	Técnico propietario o administrador |	200 orden actualizada; exige Version
DELETE /api/ordenes/{id}?version=N  |	Administrador   |	204 si está pendiente y coincide Version

Cuerpos definidos en Dominio/Modelos.cs: LoginSolicitud, ClienteSolicitud, EquipoSolicitud, OrdenSolicitud y AvanceSolicitud. Una petición sin token válido devuelve 401. Un usuario autenticado sin el rol requerido recibe 403. Nunca se confía en un usuario_id enviado por el teléfono.

## Seguridad y sesión
Contraseñas con BCrypt; hash no incluido en respuestas. JWT firmado y con expiración de dos horas. La clave de firma y conexión están en user-secrets o variables de entorno. SecureStorage guarda el token. Preferences guarda el servidor y último nombre de usuario, nunca la contraseña. El login se solicita al abrir; recordar usuario no significa entrar sin contraseña. Al cerrar sesión se elimina token, identidad en memoria y copia SQLite. Una respuesta 401 durante la sesión vuelve al login. Un 403 no cierra sesión: informa falta de permiso. El cierre local de sesión no revoca un JWT ya copiado; el token expira por tiempo. No se implementó una lista de revocación ni refresh tokens.

## SQLite sin sincronización
Guarda la última lista recibida, con fecha y clave compuesta por servidor/usuario. Se usa solo ante fallos de conexión o timeout, nunca para ocultar 401/403 ni errores del servidor. Se muestra como copia y queda sin edición. El detalle de esa copia también es de solo lectura. Al modificar órdenes se invalida la copia; al volver al listado se descarga la versión del servidor. No se promete login offline ni sincronización posterior de escrituras.

## Despliegue y trabajo en equipo
La API compartida está desplegada en Render y usa una base PostgreSQL en Neon. La app apunta a https://servicio-tecnico-api-l902.onrender.com/.
Cada integrante puede tener su propia base PostgreSQL local para desarrollar el servidor. Las pruebas contra Render modifican la misma base compartida, por lo que los registros de prueba se identifican con el nombre de quien los creó.
El flujo de trabajo usa una rama por tarea, Commit y Push desde GitHub Desktop, y Pull Request hacia main.
Las respuestas 401, 403 y 404 por rol se probaron en la nube.

## Límites
La app es para un taller, no una plataforma multiempresa. El listado se descarga completo, adecuado al volumen de la demostración; faltaría paginación para miles de órdenes. No hay pagos, inventario, fotografías, recuperación de contraseña ni alta de usuarios desde la app. Finalizada significa reparación completada; no modela entrega física ni cobro. La versión de órdenes protege estados concurrentes; los catálogos usan guardado simple y la última edición prevalece.

## Uso de IA
La primera implementación y la documentación fueron asistidas por IA. El equipo proporcionó los archivos del proyecto, probó los cambios en Windows y los incorporó mediante una rama y un Pull Request. La revisión debe incluir pruebas en un equipo y comprensión de autenticación, permisos, reglas, persistencia y navegación. El estado de verificación técnico está separado en VERIFICACION.md.