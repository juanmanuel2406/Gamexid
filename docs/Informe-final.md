# GameX ID · Recepción y control de stock en Gaming City

**Proyecto Final · Análisis de Sistemas · Instituto de Nivel Superior Comenio**

Juan Manuel Goncalves de Faria · Diciembre de 2026

Borrador de cierre para completar con la evidencia de la defensa

## Problema y objetivo

Cuando una sucursal recibe dos productos del mismo modelo, leer dos veces el EAN permite identificar el modelo, pero no demuestra que llegaron dos unidades distintas. Además, la cantidad que figura en el portal puede diferir de la mercadería efectivamente recibida. El objetivo de GameX ID es poder responder qué se esperaba, qué se recibió, quién lo registró y en qué sede quedó cada unidad.

## Del relevamiento al diseño

La conversación inicial identifica el uso de un lector que funciona como teclado y la necesidad de distinguir producto y unidad. El operador coteja el documento y las cajas. El encargado sigue las diferencias y el administrador gestiona las sedes. La interfaz propone coincidencias y el operador decide antes de guardar.

| Etapa | Trabajo documentado | Evidencia |
| --- | --- | --- |
| Agosto y septiembre | Modelo inicial, usuarios y recepción con lector | Migraciones y antecedente FastScan |
| Octubre | Integridad de inventario, pedidos, catálogo y ajustes de interfaz | Migraciones, notas de octubre y avance del 2/10 |
| Noviembre | Documentación, asistente, selección de sede y armado | Manuales del 3/11 y actualización del 13/11 |
| Diciembre | Revisión de PDF, compatibilidad, IVA, búsqueda de placas y consolidación | Historial Git y [verificación](Pruebas.md) |

## Resultados y alcance

El sistema distingue el catálogo externo del inventario registrado. Un pedido permite contrastar cantidades previstas y recibidas. Cada serial confirmado se vincula a una unidad y un movimiento de ingreso. El estado parcial conserva visible la diferencia pendiente. En el depósito central también existe un circuito de ingreso manual.

El armado por sucursal y el asistente complementan la consulta de productos. El vendedor revisa disponibilidad, impuestos y compatibilidad antes de entregar un presupuesto. Las decisiones de recepción permanecen a cargo de la persona que controla la mercadería.

## Factibilidad y evaluación

El lector como teclado aprovecha equipos existentes. La operación requiere conectividad, usuarios habilitados y capacitación para distinguir EAN de serial. Los costos a registrar son alojamiento, base administrada, consumo del asistente y horas de soporte. Para evaluar el beneficio, comparar pedidos equivalentes antes y durante un piloto. Medir minutos por pedido, errores por cada cien unidades y diferencias que quedan sin resolver. No hay una medición de ahorro confirmada en los materiales revisados.

## Conclusiones y lecciones aprendidas

Separar la identidad del producto de la unidad permite detectar una segunda lectura de la misma caja. Separar la cantidad esperada de la recibida permite cerrar una recepción parcial sin perder la diferencia. La revisión humana del PDF evita que un cambio de formato se transforme automáticamente en un movimiento. Por último, una API puede responder aunque la base o el catálogo estén fuera de servicio. Por eso la prueba de la demo debe incluir cada dependencia.

El siguiente paso operativo es un piloto controlado en una sucursal. Para el cierre académico quedan por anexar los resultados del ensayo, las capturas vigentes y los aportes individuales verificables.

**Anexos** · [Diseño y API](Tecnica.md) · [Ejemplo de uso](Manual.md) · [Pruebas](Pruebas.md)
