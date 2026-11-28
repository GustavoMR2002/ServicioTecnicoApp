# Inicio en Visual Studio 2026

## 1. Extraer y abrir

1. Extrae el ZIP. Mueve la carpeta ServicioTecnicoApp a `C:\Users\gusta\Proyectos\ServicioTecnicoApp` o una ubicación corta sin OneDrive.
2. Abre `ServicioTecnicoApp.slnx` desde Visual Studio 2026.
3. Espera a que NuGet restaure los paquetes. Debe estar instalada la carga de trabajo de .NET MAUI y .NET 10.
4. Verás tres proyectos. La app es `ServicioTecnicoApp.Movil`, el servidor es `ServicioTecnicoApp.Api` y las reglas compartidas son `ServicioTecnicoApp.Dominio`.

No reemplaces Última Milla ni copies estos archivos sobre aquel proyecto.

## 2. PostgreSQL y configuración local

1. Instala PostgreSQL para Windows con pgAdmin si aún no lo tienes. Conserva la contraseña del usuario postgres.
2. En pgAdmin: Servidores → tu servidor → Bases de datos → Crear → Base de datos. Nombre: `servicio_tecnico`.
3. Abre PowerShell dentro de la carpeta que contiene ServicioTecnicoApp.slnx.
4. Ejecuta:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Configurar-Local.ps1
```

El permiso de ejecución se aplica a ese proceso. El script solicita los datos de la base, crea una clave de firma aleatoria y guarda la configuración en user-secrets, fuera del repositorio.
La contraseña que elijas para administrador corresponde a `admin`. La otra corresponde a `tecnico1` y `tecnico2`, cuentas de demostración.

5. En Visual Studio, clic derecho en ServicioTecnicoApp.Api → Establecer como proyecto de inicio.
6. En el selector junto a Ejecutar, elige `http`. Ejecuta con F5.
7. Debe abrir `http://localhost:5199/api/salud` con `estado: ok`.

Al iniciar con `InicializarBase=true`, se aplican las migraciones incluidas. Si la tabla de usuarios está vacía, se agregan las tres cuentas, dos clientes, dos equipos y dos órdenes de muestra. La base debe existir y las claves de seed deben estar configuradas.
El seed no borra ni reinicia datos y no cambia contraseñas de cuentas existentes. Cambiar las claves de seed después no modifica cuentas ya creadas.

## 3. Probar en Windows

Mantén la API ejecutándose. Puedes iniciarla en la terminal para liberar Visual Studio:

```powershell
dotnet run --project .\ServicioTecnicoApp.Api --launch-profile http
```

En Visual Studio, establece ServicioTecnicoApp.Movil como proyecto de inicio y selecciona Windows Machine. Ejecuta.
En el login deja `http://localhost:5199/` como servidor. Entra con admin y la clave que configuraste.

## 4. Probar en el POCO por USB

1. Conecta el teléfono con depuración USB autorizada, igual que con Última Milla.
2. Mantén la API corriendo en la PC.
3. Abre PowerShell y ejecuta el ADB de tu instalación. Ubicación habitual:

```powershell
& "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" devices
& "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" reverse tcp:5199 tcp:5199
```

Si esa ubicación no existe, consulta la ruta del SDK Android en Visual Studio y localiza `platform-tools\adb.exe`. No es un fallo de la app.
4. En Visual Studio selecciona tu Xiaomi/POCO y ejecuta ServicioTecnicoApp.Movil.
5. En el login usa `http://localhost:5199/`. El `adb reverse` lleva ese puerto del teléfono a la PC. Repítelo después de desconectar el cable o reiniciar el teléfono.

Para el emulador Android, usa `http://10.0.2.2:5199/`, sin adb reverse.
Para Render, usa su URL HTTPS y ya no necesitas cable ni reverse.

## 5. Primera demostración

1. Entra como admin, crea un cliente y un equipo.
2. Crea una orden con una falla de al menos 10 caracteres y asígnala a tecnico1.
3. Edita la orden pendiente y comprueba el guardado.
4. Cierra sesión y entra como tecnico1. Solo debe ver sus órdenes.
5. Abre la orden, pulsa Iniciar reparación, escribe diagnóstico y solución de al menos 10 caracteres y finaliza.
6. Comprueba que todos los campos y acciones de modificación quedan deshabilitados.
7. Usa otra orden pendiente para probar eliminar; no se eliminan órdenes cerradas.

## Si algo falla

- API no inicia: revisa la consola, base creada, contraseña PostgreSQL y secretos.
- Móvil sin conexión: revisa URL, API ejecutándose y adb reverse.
- Login rechazado: usa las claves que configuraste; no hay una contraseña fija en el ZIP.
- API tarda: al usar Render puede necesitar despertar; vuelve a intentar después.
- Conflicto al guardar: otro cambio modificó la orden; pulsa Actualizar y revisa antes de repetir.
- Icono antiguo: Compilar → Limpiar solución → Recompilar solución; si persiste, desinstala la app de prueba.

No cambies simultáneamente API, teléfono y base al diagnosticar: primero salud, luego login y por último la app.
