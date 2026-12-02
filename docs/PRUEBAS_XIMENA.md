# Pruebas de interfaz, conexión y SQLite — Ximena

- **Rama:** ximena/pruebas-interfaz
- **Commit base:** main (ver en History de GitHub Desktop)
- **Servidor:** https://servicio-tecnico-api-l902.onrender.com/
- **Dispositivo:** Windows (Windows Machine, net10.0-windows10.0.19041.0, Debug desde Visual Studio 2026)


## Resumen

| ID | Prueba | Dispositivo | Cuenta | Estado |
|----|--------|-------------|--------|--------|
| X01 | Acceso y sesión | Windows | admin | Aprobado |
| X02 | Búsqueda y filtros | Windows | admin | Aprobado |
| X03 | Carga y doble toque | Windows | admin | Aprobado |
| X04 | Validaciones y estados | Windows | tecnico1 / admin | En curso (parte técnico aprobada; cancelación pendiente) |
| X05 | Navegación y orientación | | | Pendiente |
| X06 | Roles y datos compartidos | | | Pendiente |
| X07 | Pérdida de red con copia | | | Pendiente |
| X08 | Fallo al guardar | | | Pendiente |
| X09 | Persistencia SQLite al cerrar | | | Pendiente |

---

## X01 - Acceso y sesión
- **Fecha:** 02/12/2026
- **Dispositivo:** Windows
- **Cuenta:** admin
- **Pasos:** Login con contraseña incorrecta; login correcto; cerrar sesión.
- **Esperado:** Error entendible con clave incorrecta. Al cerrar sesión vuelve al acceso, recuerda el usuario y pide la contraseña.
- **Real:** Con contraseña incorrecta aparece el mensaje "Usuario o contraseña incorrectos." debajo del botón Iniciar sesión. Con la contraseña correcta entra al listado "Órdenes de servicio". Al pulsar Cerrar sesión regresa al login con el usuario "admin" ya escrito y el campo Contraseña vacío.
- **Estado:** Aprobado
- **Observación:** Con el campo de contraseña vacío, al pulsar Iniciar sesión no ocurre nada ni se muestra mensaje. No se envía la solicitud, pero sería más claro mostrar un aviso como "Escribe tu contraseña".
- **Evidencia:** [Error](evidencias/ximena/X01-error.png), [Listado](evidencias/ximena/X01-listado.png), [Logout](evidencias/ximena/X01-logout.png)

## X02 - Búsqueda y filtros
- **Fecha:** 02/12/2026
- **Dispositivo:** Windows
- **Cuenta:** admin
- **Pasos:** Buscar cliente conocido; limpiar; probar filtros de estado; combinar filtro + búsqueda; buscar texto imposible y limpiar.
- **Esperado:** Resultados correctos; con texto imposible aparece lista vacía y se recupera al limpiar.
- **Real:**
  - Búsqueda "Juan Alberto Cisneros" con filtro Todas: muestra solo la Orden #6 (Celular Oppo HM Lite 11, En reparación).
  - Filtro Pendiente sin búsqueda: muestra solo órdenes Pendiente (#5 Roberto Pérez y #1 Laura Sánchez).
  - Filtro Pendiente + búsqueda "Laura Sánchez": muestra solo la Orden #1 (Laptop Lenovo IdeaPad 5, Pendiente).
  - Texto imposible: aparece el mensaje de lista vacía ("No hay órdenes que coincidan...") y el listado se recupera al limpiar la búsqueda.
  - Al limpiar la búsqueda vuelve el listado completo.
- **Estado:** Aprobado
- **Evidencia:** [Búsqueda](evidencias/ximena/X02-busqueda.png), [Filtro Pendiente](evidencias/ximena/X02-filtro-pendiente.png), [Combinado](evidencias/ximena/X02-combinado.png), [Lista vacía](evidencias/ximena/X02-lista-vacia.png)

## X03 - Carga y doble toque
- **Fecha:** 02/12/2026
- **Dispositivo:** Windows
- **Cuenta:** admin
- **Orden usada:** #7 (creada para la prueba: "Prueba Ximena – no enciende")
- **Pasos:** Editar la falla de la orden #7 y guardar observando el indicador; pulsar Guardar dos veces rápido.
- **Esperado:** Se ve el indicador de actividad; la operación no se duplica.
- **Real:** Al guardar aparece el indicador de carga (círculo verde) y los textos y botones de la pantalla se ven atenuados mientras termina la operación. Con dos toques rápidos en "Guardar datos de la orden" se mostró un solo mensaje de guardado y la orden #7 aparece una sola vez en el listado.
- **Estado:** Aprobado
- **Evidencia:** [Cargando](evidencias/ximena/X03-cargando.png)

## X04 - Validaciones y estados
- **Fecha:** 02/12/2026
- **Dispositivo:** Windows
- **Cuentas:** tecnico1 (Gustavo Moreno) para la orden #7; admin para la cancelación
- **Orden usada:** #7
- **Pasos:** Iniciar reparación; intentar finalizar con diagnóstico/solución < 10 caracteres; completar, guardar y finalizar; reabrir. Como admin, cancelar otra orden con motivo corto y luego válido.
- **Esperado:** No permite finalizar con textos cortos; finaliza con datos válidos; la orden finalizada queda de solo consulta; cancelación rechaza motivo corto y acepta el válido.
- **Real:**
  - Con tecnico1, la orden #7 aparece en su listado. Al pulsar "Iniciar reparación" muestra "Cambio guardado correctamente." y el estado cambia a En reparación.
  - Con diagnóstico "malo" y solución "cambio", al pulsar "Finalizar reparación" no permite finalizar; la orden sigue En reparación.
  - Con diagnóstico "Fuente de poder dañada" y solución "Se reemplazó la fuente de poder", se guardó el avance y se finalizó: el estado cambió a Finalizada.
  - Al reabrir la orden #7 finalizada no permite editar Falla, Diagnóstico ni Solución; los botones "Iniciar reparación" y de guardar aparecen pero están deshabilitados. Solo permite regresar al listado.
  - Cancelación como admin: pendiente.
- **Estado:** Parte del técnico aprobada; cancelación pendiente
- **Observaciones:**
  - Al pulsar "Finalizar reparación" con textos cortos no aparece un mensaje nuevo; solo está el texto de ayuda pequeño debajo de Solución, que tiene muy poco contraste y casi no se lee. Un usuario podría pensar que el botón no funciona.
  - El botón "Iniciar reparación" sigue visible cuando la orden ya está En reparación o Finalizada (deshabilitado en la orden finalizada). Podría ocultarse para que sea más claro.
  - El mensaje de éxito "Cambio guardado correctamente." se muestra en color rojo/naranja, color que suele asociarse con errores.
- **Evidencia:** [En reparación](evidencias/ximena/X04-en-reparacion.png), [Solo consulta](evidencias/ximena/X04-solo-consulta.png)

## X05 - Navegación y orientación
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Pasos:** Recorrer acceso, listado, detalle y catálogos; en Android girar horizontal/vertical, bajar al último control y abrir teclado.
- **Esperado:** Todos los controles accesibles, sin recortes.
- **Real:** 
- **Estado:** Pendiente
- **Evidencia:** 

## X06 - Roles y datos compartidos
- **Fecha:** 
- **Dispositivos:** 
- **Cuentas:** admin / tecnico1 / tecnico2
- **Pasos:** Comparar lo que ve admin y cada técnico; guardar un cambio en un equipo y actualizar en otro.
- **Esperado:** Admin ve todas las órdenes y catálogos; cada técnico solo las suyas; el cambio aparece al actualizar (no en tiempo real).
- **Real:** 
- **Nota preliminar:** En las pruebas X01-X04 se observó que admin ve los botones Nueva orden, Clientes y Equipos, y que tecnico1 no los ve en su listado. Falta completar la prueba.
- **Estado:** Pendiente
- **Evidencia:** 

## X07 - Pérdida de red con copia disponible
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Dato anotado:** 
- **Pasos:** Cargar listado con internet; desconectar red; pulsar Actualizar; abrir un detalle; reconectar y actualizar.
- **Esperado:** Muestra copia local con fecha y aviso de solo consulta; el detalle no permite guardar; al reconectar vuelve a consultar el servidor.
- **Real:** 
- **Estado:** Pendiente
- **Evidencia:** 

## X08 - Fallo al guardar
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Valor original:** 
- **Pasos:** Escribir cambio válido; desconectar red; guardar; reconectar y reabrir; repetir el cambio con internet.
- **Esperado:** Muestra error, recupera los controles y no dice que guardó; el servidor conserva el valor original; con internet sí guarda.
- **Real:** 
- **¿Se perdió el texto escrito?:** 
- **Estado:** Pendiente
- **Evidencia:** 

## X09 - Persistencia real después de cerrar la app
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Datos anotados:** 
- **Pasos:** Cargar listado y cerrar app sin cerrar sesión; punto de interrupción (F9) en `Nav.Inicio();` de `EntrarAsync` en `LoginViewModel.cs`; F5 e iniciar sesión con internet; al detenerse, desconectar red y continuar (F5).
- **Esperado:** La carga falla por red y aparece la copia SQLite de la ejecución anterior con los datos anotados y aviso de solo consulta.
- **Real:** 
- **Estado:** Pendiente
- **Evidencia:** 

---

## Errores encontrados
| Prueba | Cómo repetirlo | Archivo relacionado | ¿Corregido? |
|--------|----------------|---------------------|-------------|
| — | Hasta ahora no se encontraron errores funcionales | — | — |

## Observaciones generales (usabilidad)
- Varios textos (título de la app en el login, etiquetas como "Servidor", fechas y textos de ayuda) usan azul oscuro sobre fondo oscuro y casi no se leen en Windows.
- Mensajes de éxito en rojo/naranja (ver X04).
- Falta de aviso al intentar entrar sin contraseña (ver X01).

## Limitaciones
- Pruebas X01-X04 realizadas solo en Windows; Android pendiente.
- La barra de herramientas de depuración de Visual Studio aparece en las capturas porque la app se ejecutó en modo Debug.