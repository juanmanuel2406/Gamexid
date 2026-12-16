# Gamexid · operación del 16 de diciembre de 2026

## Antes de publicar

Esta versión requiere una migración y un servicio de correo. No cambiar el acceso del piloto hasta probar con una base separada que un administrador pueda activar su cuenta, iniciar sesión y recibir un código. La publicación y la restauración de Aiven siguen pendientes.

1. Preparar un MySQL de pruebas con credenciales y certificado propios. Mantener la validación TLS. Configurar `ConnectionStrings__GamexidDatabase`, `Database__CaCertificate` y `Access__KeysPath` en el entorno privado del servicio. Persistir las claves de protección para conservar el acceso TOTP. La cuenta del proceso debe poder escribir en esa ruta.
2. Configurar `Mail__Host`, `Mail__Port` (587 por defecto), `Mail__User`, `Mail__Password`, `Mail__From` y `Mail__PublicUrl` (origen HTTPS de Angular). Usar SMTP con STARTTLS y un buzón de prueba. En desarrollo se admiten enlaces a localhost. En el VPS usar el archivo privado `/etc/gamexid/api.env` con permisos restringidos.
3. Revisar el SQL generado con `dotnet ef migrations script --project Gamexid.Services --startup-project Gamexid.Api` desde backend. Con una copia restaurable y en la base de pruebas, ejecutar `dotnet run --project Gamexid.Api -- --migrate`. La migración copia la relación del pedido y la fecha de escaneo a SerializedUnits. Conserva la tabla antigua como ArchivedOrderSerials. Comparar las cantidades y verificar que la consulta siguiente dé cero antes del corte.

```sql
SELECT COUNT(*) AS diferencias
FROM ArchivedOrderSerials s LEFT JOIN SerializedUnits u ON u.Id = s.SerializedUnitId
WHERE u.Id IS NULL OR NOT (u.OrderItemId <=> s.OrderItemId)
   OR NOT (u.ScannedDate <=> s.ScannedDate) OR u.SerialNumber <> s.Serial;
```

4. En una base nueva ejecutar `dotnet run --project Gamexid.Api -- --create-admin`. Con usuarios existentes revisar que el correo del administrador sea real y accesible. Usar **Activar cuenta o recuperar contraseña** para recibir el primer enlace. Los enlaces vencen a las 24 horas. La confirmación establece una contraseña de al menos 12 caracteres y hasta 72 bytes.
5. Desde **Cuenta** invitar operadores con sede, editar y desactivar. Probar la separación de sedes con dos cuentas. El código por correo vence a los diez minutos. Cinco errores de código o contraseña bloquean el acceso por 15 minutos. El límite de IP es de diez solicitudes por minuto en el grupo de acceso. La cookie de sesión dura ocho horas. Recordar el dispositivo evita el segundo factor durante 30 días. El administrador puede configurar una app TOTP con clave manual. El cambio de contraseña invalida las sesiones y la confianza del dispositivo.
6. En **Stock** probar envío, mercadería en tránsito, recepción en destino, venta, devolución, baja y reintegro con motivo. Revisar el historial y el conteo físico por serial. El mínimo de alerta se elige en pantalla y se aplica a cada producto de la página. Las alertas no se guardan por producto. Para exportar usar Imprimir y elegir Guardar como PDF. La impresión corresponde a la página visible. Cámara disponible en navegadores con BarcodeDetector y permiso. Probar la instalación en el teléfono desde HTTPS.

## Pruebas y servicios

- `/api/health`, `/api/health/live` y `/api/access/health` responden sin consultar MySQL. `/api/health/ready` requiere sesión y verifica conexión y migraciones.
- El flujo de GitHub Actions Gamexid ejecuta compilación, pruebas, ESLint y controles de formato. El formato se valida en los módulos incorporados que figuran en los comandos de CI. Playwright usa servicios simulados salvo el caso de API real.
- En el entorno privado staging de GitHub definir `STAGING_URL` y secretos `STAGING_EMAIL`, `STAGING_PASSWORD` y `STAGING_TOTP_HEX` (clave TOTP de la cuenta de prueba en hexadecimal). Ejecutar **Comprobar staging** contra una instalación aislada con las 16 sedes y un buzón de pruebas. Nunca reutilizar una cuenta comercial.
- En backend, `dotnet run --project Gamexid.Api -- --check-db` y `dotnet run --project Gamexid.Api -- --check-gc` son diagnósticos de lectura. El segundo comprueba que haya productos para PROCESADOR AMD e INTEL. Registrar resultados antes de la demostración.
- Revisar los registros de systemd con `journalctl -u gamexid-api`. Las métricas de Gemini registran duración, resultado y uso de tokens. El costo es una estimación si se cargan `Gemini:Rates:<modelo>:Input` y `Output` en USD por millón de tokens. No incluye cargos de búsqueda. Faltan confirmar cuota de Google Search, autorización de Mercado Libre y moneda de lista con Gaming City. Mantener la confirmación manual de moneda hasta entonces.

## Despliegue y respaldo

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
| SMTP | Por asignar | Pendiente | Invitación y código |

## Seguimiento de la lista del 15 de diciembre

| Puntos | Alcance local y pendientes |
| --- | --- |
| 1–6 | Usuarios, invitaciones, recuperación, verificación por correo, TOTP, dispositivo, bitácora, roles y límites implementados. Falta SMTP real, activación y validación tras el proxy. |
| 7–11 | Configuración Nginx, actualización Angular, salud y registro de rotación. Faltan probar el servidor, resolver avisos de desarrollo y asignar responsables de rotación. |
| 12–20 | Operaciones y conteo por serial, historial, alertas por umbral en pantalla, PDF de la página visible y modelo unificado. Falta validar migración y operaciones reales. No incluye conteo por cantidad de productos sin serial ni umbrales persistentes. |
| 21–26 | Paginación, búsquedas por prefijo e índices, salud separada, carga diferida, compresión y precarga. El nombre conserva búsqueda parcial. Medir latencia y caché en el servidor. |
| 27–35 | Flujos de CI, entorno de pruebas configurable, errores, métricas, empaquetado y reversión. Pendientes instalación y ejecución remota, alertas operativas, respaldo y restauración real. |
| 36–38 | Entidades separadas, servicios, guías y diagramas. Dockerfile ya retirado. |
| 39–44 | Reintento y caché de catálogo, diagnósticos y métricas de Gemini. Pendientes permisos, cuotas, precios y comprobaciones externas. |
| 45–51 | 404, noindex, cambios de accesibilidad, colores, total móvil, conexión, cámara y manifiesto. Falta verificar móvil real, instalación y accesibilidad completa. Estados de pantalla parcialmente unificados. |
| 52–61 | Pantallas en features, servicios en core, controladores más cortos, constantes y validaciones. Se mantiene la compatibilidad de enlaces antiguos. La unificación de idioma y estilos y la reducción de métodos largos son parciales. |
