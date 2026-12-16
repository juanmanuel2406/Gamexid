# Registro de verificación · 15 de diciembre de 2026

## Backend

| Verificación | Resultado |
| --- | --- |
| Pruebas incluidas originalmente en Gamexid-Back | 91 de 91 |
| Código original con 27 pruebas nuevas | 118 de 118 |
| Código simplificado con las mismas pruebas | 118 de 118, sin diferencias de nombre ni resultado en los informes TRX |
| Compilación Release de los cinco proyectos | 0 errores y 0 advertencias |

Las pruebas añadidas cubren coincidencias de códigos, usuario activo, alcance por sede, importes, monedas e ingresos. El caso de dos unidades comprueba que leer un EAN o SKU como serial falla, repetir una lectura en el mismo renglón no duplica unidades, el estado cambia de pendiente a parcial y recibido, y una tercera unidad excede la cantidad esperada. Se verifican los movimientos, el usuario y la sede.

Las pruebas de pedidos usan EF Core en memoria, sin transacciones reales. No validan restricciones físicas, bloqueos ni reversión de MySQL. La prueba de ingreso manual incluye dos unidades serializadas y cinco unidades sin serial. El reintento duplicado devuelve conflicto.

### Segunda revisión del backend

La compilación Release terminó sin errores ni advertencias y pasaron 123 de 123 pruebas. Los cinco casos adicionales verifican quién puede crear una sede y cómo se valida al usuario antes de procesar un ingreso. Al ejecutar la API localmente, /api/health/live devolvió 200 y las consultas sin sesión a pedidos, estado del asistente y precios del armado devolvieron 401. Estas comprobaciones no utilizaron servicios externos.

## Servicios locales

Se levantaron por separado Gamexid.Api y Gamexid.Access en puertos locales temporales. Se usó una cuenta descartable sin datos comerciales y se deshabilitó el proveedor de registro de eventos de Windows solo para los procesos de prueba por falta de permiso de escritura.

| Solicitud | Respuesta |
| --- | --- |
| API · GET /api/health/live | 200 |
| API · GET /api/health sin base configurada | 503 esperado |
| API · GET /api/orders sin sesión | 401 |
| Access · GET /api/access/health | 200 |
| Access · GET /api/access/me antes y después del login | 401 y 200 |
| Access · POST /api/access/login y POST /api/access/logout | 200 y 204 |

## Angular y pruebas de interfaz

La compilación de producción terminó con una advertencia. El paquete inicial pesa 952,83 kB y excede el objetivo de 950 kB en 2,83 kB. Se mantuvo el límite original. Se utilizaron las dependencias instaladas del frontend local con Node 24.11.1. No se verificó una descarga desde cero con npm ci.

Edge ejecutó 59 casos de interfaz con servicios simulados. Los 59 pasaron. Se verificaron, entre otros, la recepción parcial, la confirmación de coincidencias, los cambios de sede, la vista móvil, la lectura de PDF, los gráficos integrados y el presupuesto con IVA. Las capturas del [manual](Manual.md) corresponden a esa ejecución.

Algunas consultas auxiliares a salud, integraciones y movimientos intentaron llegar al puerto 5000 sin un servidor real activo. El proxy registró conexión rechazada. La prueba independiente de sesión real, Aiven y PdfPig quedó omitida porque no había una credencial de prueba disponible. Estos resultados de interfaz no acreditan una operación completa contra producción.

### Revisión del frontend tras la limpieza (f43f202)

El 15 de diciembre, el paquete inicial de producción bajó a 952,40 kB. La compilación terminó con una advertencia por superar en 2,40 kB el objetivo de 950 kB.

El registro de Playwright muestra 59 casos aprobados con servicios simulados y uno omitido por falta de credenciales para la API real. El registro termina en el caso 60, sin el resumen de cierre. El 16 de diciembre se verificó el mismo commit con TypeScript y las opciones `--noEmit --noUnusedLocals --noUnusedParameters`, sin errores.

## Integraciones pendientes

Las comprobaciones de solo lectura `--check-db` y `--check-gc` no pudieron verificar los servicios externos desde el entorno de revisión. Esto no determina el estado del VPS. La respuesta local de salud sin configuración se probó aparte.

Con la configuración privada de desarrollo y conectividad, ejecutar desde backend los diagnósticos siguientes. No aplican migraciones.

```powershell
dotnet run --project Gamexid.Api -- --check-db
dotnet run --project Gamexid.Api -- --check-gc
```

Comprobar /api/health en la versión a presentar, el acceso con usuario de prueba, el catálogo de la sede, la extracción de PDF, Gemini y la cotización con fuentes reales. Registrar la versión publicada y cotejar los permisos de stock y unidades. Ver el [guion de comprobación](Revision.md).
