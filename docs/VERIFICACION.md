# Estado de verificación de la primera versión

Fecha: 27 de noviembre de 2026.

## Comprobado en el entorno de preparación

- API y Dominio compilados con SDK .NET 10.0.100: cero errores y cero advertencias después de actualizar la dependencia de criptografía.
- App Android compilada para net10.0-android: cero errores y cero advertencias. Se generó un APK firmado de depuración. El ZIP contiene fuentes, no binarios.
- 42 respuestas HTTP verificadas contra PostgreSQL 17 en una base temporal, con migraciones e inicialización reales. Se comprobaron login, aislamiento entre técnicos, ausencia de hashes en respuestas, permisos 401/403/404, altas, ediciones, eliminación permitida, relaciones protegidas, estados y conflictos de versión.
- Actualizada la dependencia de SQLite antes de la compilación Android final.
- Archivos XML, XAML, proyectos e imágenes SVG analizados sintácticamente.
- ZIP revisado para excluir bin, obj, .vs, bases locales y secretos.

## Pendiente en el entorno del estudiante

- Ejecutar la interfaz en el POCO y verificar visualmente navegación, teclado, giro, cargas y formularios.
- Compilar y ejecutar la plataforma Windows en Visual Studio 2026.
- Configurar PostgreSQL local y las contraseñas propias.
- Crear el repositorio de GitHub y desplegar API y PostgreSQL en Render/Neon.
- Verificar la copia SQLite, expiración de sesión y errores de red desde el dispositivo real.
- Repetir las pruebas de aceptación contra la URL pública y grabar el video.

Compilar Android y probar la API no equivalen a haber probado la interfaz instalada. Esta entrega es la primera versión para configurar y validar, no una certificación de que ya está lista para la defensa.

El script pruebas/probar_api.py usa Python estándar. Ejecútalo solo contra una base de desarrollo: crea datos ficticios y conserva dos órdenes cerradas para comprobar sus bloqueos. Solicita las claves por consola. No requiere instalar bibliotecas de Python.
