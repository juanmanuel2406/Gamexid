# Anexo técnico · Diciembre de 2026

## Arquitectura y datos

La aplicación Angular 20 envía solicitudes HTTP a la API en ASP.NET Core 9. En desarrollo, el proxy de Angular dirige /api a 127.0.0.1:5000. En el despliegue documentado el 13 de noviembre, Nginx servía Angular y dirigía las solicitudes a Gamexid.Api, con inicio y cierre de sesión en Gamexid.Access. Ese esquema es histórico. La versión local del 16 de diciembre concentra el acceso en Gamexid.Api, invalida las cookies anteriores y requiere activar las cuentas. Ver [operación](Operacion.md).

EF Core conecta la API con MySQL en Aiven. Las migraciones se ejecutan de forma explícita con la opción `--migrate`. Revisar el destino y el respaldo antes de aplicarlas. El diagnóstico de la aplicación y el de la base tienen rutas distintas.

## Modelo de datos

Relaciones configuradas en [GamexidDbContext](../backend/Gamexid.Services/GamexidDbContext.cs). Las cajas representan las nueve entidades de negocio. Una unidad puede existir por un ingreso manual sin estar vinculada a un pedido.

```mermaid
erDiagram
    Branches |o--o{ Users : asigna
    Branches ||--o{ Orders : recibe
    Users ||--o{ Orders : crea
    Orders ||--o{ OrderItems : contiene
    Products ||--o{ OrderItems : identifica
    OrderItems ||--o{ SerialNumbers : registra
    SerializedUnits ||--o| SerialNumbers : vincula
    Products ||--o{ SerializedUnits : identifica
    Branches |o--o{ SerializedUnits : ubica
    Users ||--o{ InventoryMovements : registra
    Branches |o--o{ InventoryMovements : origen
    Branches |o--o{ InventoryMovements : destino
    InventoryMovements ||--o{ InventoryMovementItems : detalla
    Products ||--o{ InventoryMovementItems : integra
    SerializedUnits |o--o{ InventoryMovementItems : individualiza
```

La referencia del pedido es única dentro de una sede. Cada renglón identifica un producto dentro de ese pedido. La versión del pedido permite detectar cambios concurrentes. La unidad física tiene un serial único. Para productos serializados se cuentan las unidades disponibles en la sede. Para los demás se suman entradas y se restan salidas sin unidad asociada.

## Operaciones principales

| Método y ruta | Comportamiento |
| --- | --- |
| POST /api/access/login · GET /api/access/me · POST /api/access/logout | Abrir sesión, recuperar perfil y cerrar sesión. |
| GET /api/branches · POST /api/branches | Consultar sedes. La creación exige administrador activo. |
| GET /api/catalog/products?branchId=… | Consultar el catálogo externo por identificador local. El servidor resuelve la correspondencia con el portal. Las rutas /api/access/gc son de la integración anterior. |
| GET /api/products/lookup?code=… | Resolver EAN, SKU o serial. Un 404 puede ofrecer sugerencias y un 409 indica ambigüedad. |
| GET /api/inventory/stock?branchId=… · GET /api/inventory/movements | Consultar existencias y movimientos. Comprobar los permisos por operación. El método Stock valida una sede activa pero no compara por sí mismo la asignación del usuario. La consulta de unidades también permite omitir la sede. Verificar la política esperada antes de la demo. |
| POST /api/inventory/receipts | Registrar ingreso manual al depósito central de Morón. |
| POST /api/documents/extract | Extraer una propuesta de un PDF para revisión. |
| GET y POST /api/orders · POST /api/orders/{id}/serials | Listar y crear pedidos. Registrar un serial genera unidad y movimiento, y actualiza el estado. |
| POST /api/pc-builder/options · POST /api/pc-builder/quote | Consultar opciones por sede y cotizar. El presupuesto no reserva unidades. |
| POST /api/chat/ask | Consultar el asistente con contexto. Las herramientas del asistente son de lectura. |
| GET /api/health/live · GET /api/health | Distinguir proceso activo de base conectada y migraciones al día. |

El catálogo externo, las cotizaciones y las respuestas del asistente no sustituyen el registro físico de ingresos. La disponibilidad de cada integración debe comprobarse de forma independiente.
