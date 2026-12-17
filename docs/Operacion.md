# Gamexid · operación del 17 de diciembre de 2026

## Antes de publicar

El acceso es interno. Solo un administrador puede dar de alta usuarios. No se necesita un servidor de correo.

1. Preparar un MySQL de pruebas con credenciales y certificado propios. Mantener la validación TLS. Configurar `ConnectionStrings__GamexidDatabase`, `Database__CaCertificate` y `Access__KeysPath` en el entorno privado del servicio. Persistir las claves de protección para conservar el acceso TOTP. La cuenta del proceso debe poder escribir en esa ruta.
2. Preparar la lista privada de usuarios y sedes. La migración InternalUsernames renombra Email a Username y quita los enlaces y códigos de correo. Revisar las cuentas heredadas antes del cambio. Mantener sus identificadores para preservar el historial y habilitar únicamente las cuentas verificadas.
3. Revisar el SQL generado con `dotnet ef migrations script --project Gamexid.Services --startup-project Gamexid.Api` desde backend. Con una copia restaurable y en la base de pruebas, ejecutar `dotnet run --project Gamexid.Api -- --migrate`. La migración copia la relación del pedido y la fecha de escaneo a SerializedUnits. Conserva la tabla antigua como ArchivedOrderSerials. Comparar las cantidades y verificar que la consulta siguiente dé cero antes del corte.

```sql
SELECT COUNT(*) AS diferencias
FROM ArchivedOrderSerials s LEFT JOIN SerializedUnits u ON u.Id = s.SerializedUnitId
WHERE u.Id IS NULL OR NOT (u.OrderItemId <=> s.OrderItemId)
   OR NOT (u.ScannedDate <=> s.ScannedDate) OR u.SerialNumber <> s.Serial;
```

4. En una base vacía, ejecutar `dotnet run --project Gamexid.Api -- --create-admin` desde backend. Usar una contraseña individual de al menos 12 caracteres y hasta 72 bytes.
5. En **Mi cuenta → Usuarios**, crear operadores con una sede activa. Verificar que tengan acceso solo a su sucursal. El administrador puede cambiar permisos, restablecer contraseñas y desactivar cuentas. Cada usuario puede cambiar su clave en Mi cuenta. La sesión dura ocho horas. Cinco intentos fallidos bloquean el acceso por quince minutos. La app autenticadora es opcional para administradores.
6. En **Stock** probar envío, mercadería en tránsito, recepción en destino, venta, devolución, baja y reintegro con motivo. Revisar el historial y el conteo físico por serial. El mínimo de alerta se elige en pantalla y se aplica a cada producto de la página. Las alertas no se guardan por producto. Para exportar usar Imprimir y elegir Guardar como PDF. La impresión corresponde a la página visible. Cámara disponible en navegadores con BarcodeDetector y permiso. Probar la instalación en el teléfono desde HTTPS.

## Pruebas y servicios

- `/api/health`, `/api/health/live` y `/api/access/health` responden sin consultar MySQL. `/api/health/ready` requiere sesión y verifica conexión y migraciones.
- El flujo de GitHub Actions Gamexid ejecuta compilación, pruebas, ESLint y controles de formato. El formato se valida en los módulos incorporados que figuran en los comandos de CI. Playwright usa servicios simulados salvo el caso de API real.
- En el entorno privado staging de GitHub definir `STAGING_URL` y secretos `STAGING_USERNAME`, `STAGING_PASSWORD` y, si se activó la app autenticadora, `STAGING_TOTP_HEX` (clave TOTP en hexadecimal). Ejecutar **Comprobar staging** contra una instalación aislada con las 16 sedes y una cuenta de prueba. Nunca reutilizar una cuenta comercial.
- En backend, `dotnet run --project Gamexid.Api -- --check-db` y `dotnet run --project Gamexid.Api -- --check-gc` son diagnósticos de lectura. El segundo comprueba que haya productos para PROCESADOR AMD e INTEL. Registrar resultados antes de la demostración.
- Revisar los registros de systemd con `journalctl -u gamexid-api`. Las métricas de Gemini registran duración, resultado y uso de tokens. El costo es una estimación si se cargan `Gemini:Rates:<modelo>:Input` y `Output` en USD por millón de tokens. No incluye cargos de búsqueda. Faltan confirmar cuota de Google Search, autorización de Mercado Libre y moneda de lista con Gaming City. Mantener la confirmación manual de moneda hasta entonces.

## Despliegue y respaldo

En el VPS, Nginx sirve Angular y dirige todas las rutas `/api/` al servicio `gamexid-api` en el puerto local 5099. Verificar en HTTP y HTTPS que las reglas específicas de login y logout también usen ese puerto. La cuenta del sistema se administra en Gamexid, sin sincronización de contraseñas con el Portal.

En una instalación preparada, Nginx usa la raíz `/opt/gamexid/current/web` y los fragmentos de frontend y backend en el servidor HTTPS. Reemplazar los bloques anteriores para evitar rutas duplicadas. Comprobar `nginx -t`. Si está instalado el módulo estático de Brotli activar `brotli_static on`. La compilación genera archivos .br y Nginx tiene gzip como alternativa. El usuario Linux gamexid-access se conserva como identidad del proceso. Retirar el servicio piloto solo tras validar la transición.

El flujo manual **Preparar versión** empaqueta para Linux x64. Para desplegar en staging se requiere una instalación inicial con enlace current, servicio actualizado y el script revisado en /opt/gamexid/release.sh. Configurar `STAGING_HOST`, `STAGING_KEY` y `STAGING_KNOWN_HOSTS` con una cuenta de despliegue limitada, y habilitar la variable `GAMEXID_DEPLOY` con el valor enabled. El flujo no aplica migraciones. La vuelta atrás del código se realiza con `sudo /opt/gamexid/release.sh rollback`. No revierte el esquema ni los datos. La primera transición desde el piloto requiere un plan separado para el esquema y el acceso.

Para verificar un respaldo, elegir un punto de recuperación de Aiven, restaurarlo en una instancia aislada y registrar fecha, responsable e identificador de respaldo. Apuntar solo la configuración de staging a esa instancia. Comparar recuentos de Users, Orders, SerializedUnits e InventoryMovements, comprobar la consulta de diferencias y probar login y lectura de un pedido. Registrar duración y resultado. **No se verificó una restauración real.**

## Registro de rotación

Guardar los valores en el gestor privado. Emitir la clave nueva, actualizar el entorno, reiniciar, validar el servicio y recién entonces revocar la anterior. Registrar fecha efectiva y responsable al completar cada operación.

| Servicio | Responsable asignado | Cambio efectivo | Verificación |
| --- | --- | --- | --- |
| Gemini | Por asignar | Pendiente | Consulta de prueba |
| Gaming City | Por asignar | Pendiente | Catálogo de ambas plataformas |
| Aiven | Por asignar | Pendiente | Conexión TLS y lectura |

## Seguimiento de la lista del 15 de diciembre

| Puntos | Alcance local y pendientes |
| --- | --- |
| 1–6 | Acceso interno por usuario, roles, sede, cambio de contraseña y TOTP opcional. |
| 7–11 | Configuración Nginx, actualización Angular, salud y registro de rotación. Faltan probar el servidor, resolver avisos de desarrollo y asignar responsables de rotación. |
| 12–20 | Operaciones y conteo por serial, historial, alertas por umbral en pantalla, PDF de la página visible y modelo unificado. Falta validar migración y operaciones reales. No incluye conteo por cantidad de productos sin serial ni umbrales persistentes. |
| 21–26 | Paginación, búsquedas por prefijo e índices, salud separada, carga diferida, compresión y precarga. El nombre conserva búsqueda parcial. Medir latencia y caché en el servidor. |
| 27–35 | Flujos de CI, entorno de pruebas configurable, errores, métricas, empaquetado y reversión. Pendientes instalación y ejecución remota, alertas operativas, respaldo y restauración real. |
| 36–38 | Entidades separadas, servicios, guías y diagramas. Dockerfile ya retirado. |
| 39–44 | Reintento y caché de catálogo, diagnósticos y métricas de Gemini. Pendientes permisos, cuotas, precios y comprobaciones externas. |
| 45–51 | 404, noindex, cambios de accesibilidad, colores, total móvil, conexión, cámara y manifiesto. Falta verificar móvil real, instalación y accesibilidad completa. Estados de pantalla parcialmente unificados. |
| 52–61 | Pantallas en features, servicios en core, controladores más cortos, constantes y validaciones. Se mantiene la compatibilidad de enlaces antiguos. La unificación de idioma y estilos y la reducción de métodos largos son parciales. |
