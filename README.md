# GameX ID

## Versión del 17 de diciembre

Revisá la [guía de operación](docs/Operacion.md) para configurar usuarios internos, migración, pruebas y vuelta atrás. El administrador crea las cuentas y asigna sus permisos en Mi cuenta. El acceso requiere usuario y contraseña, sin registro público.

```mermaid
flowchart LR
  Web[Angular 20] --> Proxy[Nginx]
  Proxy --> API[Gamexid.Api]
  API --> DB[(MySQL)]
  API --> GC[Gaming City]
  API --> AI[Gemini]
```

Proyecto Final de Análisis de Sistemas. Aplicación para controlar ingresos y pedidos de Gaming City, distinguir el producto comercial de cada unidad física y consultar stock por sucursal.

| Carpeta | Contenido |
| --- | --- |
| [backend](backend/README.md) | Solución de Visual Studio con la API, acceso, modelos, servicios, migraciones y pruebas |
| [frontend](frontend/README.md) | Aplicación Angular, configuración de desarrollo y pruebas de interfaz |
| [docs](docs/Revision.md) | Revisión de la consigna y anexos de la entrega |

## Ejecutar en desarrollo

Se necesita el SDK de .NET 9, Node.js con npm y la configuración privada descrita en [backend/README.md](backend/README.md). Se probó con SDK 9.0.318 y Node 24.11.1. Confirmá con `dotnet --list-sdks` que la terminal detecte la versión 9.

Abrí dos terminales desde la raíz del repositorio. En la primera ejecutá la API.

```powershell
cd backend
dotnet run --project Gamexid.Api
```

En la segunda instalá las dependencias al clonar o cambiar el archivo de bloqueo y arrancá Angular.

```powershell
cd frontend
npm ci
npm start
```

Abrí http://localhost:4200. El proxy envía las consultas a http://localhost:5000. El inicio de sesión local lo atiende la API. El servicio independiente de acceso corresponde al despliegue heredado.

## Verificar

Desde la raíz, con las dependencias instaladas y el puerto 4200 libre, ejecutá estas comprobaciones.

```powershell
dotnet test backend/Gamexid.sln -c Release
cd frontend
npm run build
npm test
```

Las pruebas de interfaz usan Edge. La prueba de integración real requiere una sesión de prueba configurada y la API conectada a MySQL. Consultá [los resultados y límites](docs/Pruebas.md) antes de la demo.

## Entrega

- [Revisión de requisitos y pendientes](docs/Revision.md)
- [Informe final en preparación](docs/Informe-final.md)
- [Modelo de datos y operaciones](docs/Tecnica.md)
- [Manual complementario](docs/Manual.md)
- [Comparación de versiones](docs/Versiones.md)

Mantené las claves, certificados privados, archivos de clientes y resultados locales de prueba fuera de Git.
