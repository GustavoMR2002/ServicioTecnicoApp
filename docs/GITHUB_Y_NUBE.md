# GitHub y nube

## Repositorio desde GitHub Desktop

1. Extrae el ZIP en la ubicación definitiva y abre GitHub Desktop.
2. File → Add local repository → Choose: selecciona la carpeta que contiene `ServicioTecnicoApp.slnx` y `.gitignore`.
3. Si indica que no es un repositorio, pulsa **create a repository here**. Revisa que la carpeta final sea esa misma, sin crear ServicioTecnicoApp/ServicioTecnicoApp por accidente.
4. Nombre del repositorio: `ServicioTecnicoApp`. No agregues otro .gitignore: ya está incluido.
5. Revisa Changes: no deben aparecer bin, obj, .vs ni contraseñas.
6. Summary: `Base inicial de Servicio Técnico App`. Pulsa Commit to main si aún hay cambios pendientes.
7. Pulsa Publish repository. Puede ser privado mientras desarrollas; decide la visibilidad de acuerdo con la entrega.
8. Tras cada bloque que funcione, haz commit y Push origin.

No se ha creado ni publicado ningún repositorio por ti. Estos pasos conectan tu copia con tu cuenta.
Si se unen compañeros: Settings → Collaborators en GitHub; cada uno clona el repo, configura sus propios secretos y trabaja en una rama. La API y la app permanecen juntas.

## Neon

1. Crea una base PostgreSQL y copia la cadena en formato .NET: `Host=...;Database=...;Username=...;Password=...;SSL Mode=VerifyFull;...`.
2. No pegues esa cadena en appsettings.json, documentación, mensajes ni GitHub.
3. Para migraciones usa la conexión directa de Neon. La API puede usar la conexión agrupada (pooled).
4. La base local es de desarrollo; Neon es otra base. Una migración local no actualiza Neon.

## Render

Crea un Web Service vinculado al repositorio, con entorno Docker y Dockerfile en la raíz. El Dockerfile publica solo la API y Dominio, no intenta compilar Android.
Configura estas variables en Environment:

| Variable | Valor |
|---|---|
| ConnectionStrings__Taller | Cadena PostgreSQL de Neon en formato .NET |
| Jwt__Clave | Clave aleatoria de al menos 32 bytes, distinta de la local |
| InicializarBase | true durante el primer arranque controlado |
| Seed__ClaveAdministrador | Contraseña elegida para admin, entre 10 y 72 caracteres |
| Seed__ClaveTecnico | Contraseña elegida para las dos cuentas técnicas de demostración |

`PORT` lo proporciona el alojamiento. El Dockerfile lo lee al arrancar, no durante la compilación.
Después de crear la base y verificar la aplicación, cambia InicializarBase a false y retira las variables de seed. Conserva la cadena de conexión y la clave JWT. Usa migraciones explícitas para cambios de esquema posteriores.
No actives varias instancias ejecutando el seed al mismo tiempo; el arranque inicial está diseñado para una instancia.

Prueba `https://TU-SERVICIO.onrender.com/api/salud`. Después escribe `https://TU-SERVICIO.onrender.com/` en el campo Servidor del login de la app.
Un despliegue correcto no implica que el login funcione: prueba las cuentas y los permisos con la URL de producción.
No hay URL de nube preconfigurada porque aún debes crear los servicios en tus cuentas.

## Migraciones explícitas

Desde la raíz:

```powershell
dotnet tool restore
dotnet ef database update --project ServicioTecnicoApp.Api
```

Esto usa la configuración local. Para Neon configura temporalmente `ConnectionStrings__Taller` con la cadena directa en una terminal de confianza y ejecuta el mismo comando. Elimina esa variable al terminar. No incluyas la cadena en scripts versionados.
Las migraciones incluidas crean el esquema. `seed.sql` es una alternativa para reconstruir datos de muestra: requiere psql y hashes BCrypt proporcionados como variables, no contraseñas en texto plano. La inicialización de la API es el camino más fácil para la primera puesta en marcha.

## Entrega

Cierra Visual Studio, elimina bin/obj de los tres proyectos y .vs. Comprime la solución, los proyectos, scripts y docs. Incluye el video de respaldo por el medio que indique el profesor. Conserva la app instalada y prueba la API antes de presentar.
