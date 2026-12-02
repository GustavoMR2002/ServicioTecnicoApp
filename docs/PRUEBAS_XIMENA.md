# Pruebas de interfaz, conexión y SQLite — Ximena

- **Rama:** ximena/pruebas-interfaz
- **Commit base:** (ver en History de GitHub Desktop)
- **Servidor:** https://servicio-tecnico-api-l902.onrender.com/
- **Dispositivos:** Windows Machine / Android (modelo)

## Resumen

| ID | Prueba | Dispositivo | Cuenta | Estado |
|----|--------|-------------|--------|--------|
| X01 | Acceso y sesión | | | Pendiente |
| X02 | Búsqueda y filtros | | | Pendiente |
| X03 | Carga y doble toque | | | Pendiente |
| X04 | Validaciones y estados | | | Pendiente |
| X05 | Navegación y orientación | | | Pendiente |
| X06 | Roles y datos compartidos | | | Pendiente |
| X07 | Pérdida de red con copia | | | Pendiente |
| X08 | Fallo al guardar | | | Pendiente |
| X09 | Persistencia SQLite al cerrar | | | Pendiente |

---

## X01 - Acceso y sesión
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Pasos:** Login con contraseña incorrecta; login correcto; cerrar sesión.
- **Esperado:** Error entendible con clave incorrecta. Al cerrar sesión vuelve al acceso, recuerda el usuario y pide la contraseña.
- **Real:** 
- **Estado:** Aprobado / Falló / Pendiente
- **Evidencia:** [Ver evidencia](evidencias/ximena/X01-login.png)

## X02 - Búsqueda y filtros
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Pasos:** Buscar cliente conocido; limpiar; probar Todas, Pendiente, En reparación, Finalizada, Cancelada; combinar filtro + búsqueda; buscar texto imposible.
- **Esperado:** Resultados correctos; con texto imposible aparece lista vacía y se recupera al limpiar.
- **Real:** 
- **Estado:** 
- **Evidencia:** [Ver evidencia](evidencias/ximena/X02-filtro.png)

## X03 - Carga y doble toque
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Pasos:** Actualizar/guardar observando el indicador; dos toques rápidos en una orden de prueba.
- **Esperado:** Se ve el indicador de actividad; la operación no se duplica.
- **Real:** 
- **Estado:** 
- **Limitación:** (si fue tan rápido que no se pudo observar)
- **Evidencia:** 

## X04 - Validaciones y estados
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Orden usada:** (ID de tu orden "Prueba Ximena")
- **Pasos:** Iniciar reparación; intentar finalizar con diagnóstico/solución < 10 caracteres; completar, guardar y finalizar; reabrir. Como admin, cancelar otra orden con motivo corto y luego válido.
- **Esperado:** No permite finalizar con textos cortos; finaliza con datos válidos; la orden finalizada queda de solo consulta; cancelación rechaza motivo corto y acepta el válido.
- **Real:** 
- **Estado:** 
- **Evidencia:** 

## X05 - Navegación y orientación
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Pasos:** Recorrer acceso, listado, detalle y catálogos; en Android girar horizontal/vertical, bajar al último control y abrir teclado.
- **Esperado:** Todos los controles accesibles, sin recortes.
- **Real:** 
- **Estado:** 
- **Evidencia:** 

## X06 - Roles y datos compartidos
- **Fecha:** 
- **Dispositivos:** 
- **Cuentas:** admin / tecnico1 / tecnico2
- **Pasos:** Comparar lo que ve admin y cada técnico; guardar un cambio en un equipo y actualizar en otro.
- **Esperado:** Admin ve todas las órdenes y catálogos; cada técnico solo las suyas; el cambio aparece al actualizar (no en tiempo real).
- **Real:** 
- **Estado:** 
- **Evidencia:** 

## X07 - Pérdida de red con copia disponible
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Dato anotado:** (ID y dato visible)
- **Pasos:** Cargar listado con internet; desconectar red; pulsar Actualizar; abrir un detalle; reconectar y actualizar.
- **Esperado:** Muestra copia local con fecha y aviso de solo consulta; el detalle no permite guardar; al reconectar vuelve a consultar el servidor.
- **Real:** 
- **Estado:** 
- **Evidencia:** [Ver evidencia](evidencias/ximena/X07-sin-red.png)

## X08 - Fallo al guardar
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Valor original:** 
- **Pasos:** Escribir cambio válido; desconectar red; guardar; reconectar y reabrir; repetir el cambio con internet.
- **Esperado:** Muestra error, recupera los controles y no dice que guardó; el servidor conserva el valor original; con internet sí guarda.
- **Real:** 
- **¿Se perdió el texto escrito?:** 
- **Estado:** 
- **Evidencia:** 

## X09 - Persistencia real después de cerrar la app
- **Fecha:** 
- **Dispositivo:** 
- **Cuenta:** 
- **Datos anotados:** 
- **Pasos:** Cargar listado y cerrar app sin cerrar sesión; punto de interrupción (F9) en `Nav.Inicio();` de `EntrarAsync` en `LoginViewModel.cs`; F5 e iniciar sesión con internet; al detenerse, desconectar red y continuar (F5).
- **Esperado:** La carga falla por red y aparece la copia SQLite de la ejecución anterior con los datos anotados y aviso de solo consulta.
- **Real:** 
- **Estado:** 
- **Evidencia:** [Ver evidencia](evidencias/ximena/X09-sqlite.png)

---

## Errores encontrados
| Prueba | Cómo repetirlo | Archivo relacionado | ¿Corregido? |
|--------|----------------|---------------------|-------------|
| | | | |

## Limitaciones
-