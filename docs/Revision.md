# GameX ID · Revisión de la entrega del 18 de diciembre de 2026

La consigna está en las capturas 1 a 14 de Presentación de Proyecto Final. La lámina 13 enumera seis entregables. La 10 asigna 20 % a diseño y planificación donde la 14 asigna 20 % a participación activa. Conviene mostrar ambos con el modelo de datos, el cronograma y el historial de aportes. Las dos coinciden en análisis (20 %), desarrollo (30 %), documentación (10 %) y defensa (20 %). La 14 exige 80 % de asistencia y defensa oral obligatoria, con evaluación individual y grupal.

## Qué conservar y qué cambiar

| Material original | Se conserva | Acción antes de presentar |
| --- | --- | --- |
| 01-GamexidAnalisis, 3/11 | Problema, flujo de recepción, RF01–RF11, riesgos y factibilidad | Separar actores del negocio de los roles Administrator, Manager y Operator. Describir cómo se relevó el problema y anexar evidencia disponible. Presentar ahorro de horas como hipótesis hasta medirlo. Reemplazar “historial inmutable” por “registro de movimientos”. Agregar armado y presupuesto al alcance. |
| 02-GamexidDocumentacion, 3/11 | Angular 20, ASP.NET Core 9, EF Core, MySQL, cookies, lector y PDF | Incorporar el [anexo técnico](Tecnica.md). Distinguir la ruta de catálogo por sede de las rutas heredadas. Las migraciones se aplican explícitamente. El esquema anterior muestra siete entidades. Incorporar Users y Branches y sus relaciones. |
| 03-GamexidManual, 3/11 | Glosario, registro de ingresos, pedidos, FAQ y control de duplicados | Agregar el [ejemplo de armado](Manual.md), cambio de sede, cotización y límites del asistente. El complemento ya incluye capturas de prueba de inventario, pedido y presupuesto. |
| Actualizacion_tecnica, 13/11 | Alojamiento documentado, selección de sede y criterios de compatibilidad | Retirar “Integración pendiente del frontend” al unificar los Word. Angular ya incluye la ruta arma-tu-pc y la consulta de opciones. Reemplazar las referencias a dos carpetas definitivas por backend y frontend. Verificar la versión instalada en el VPS. |
| Informe de FastScann y conversación inicial | Antecedentes de septiembre, elección del lector y distinción entre modelo y unidad | El informe dice Análisis de Sistemas II y FastScan. Usar el [borrador de cierre](Informe-final.md) para Proyecto Final. Evitar adjuntar conversaciones privadas. |
| Avance del 2/10 y Asistente IA del 7/11 | Hitos históricos del desarrollo | Las credenciales pendientes, cifras de pruebas y servicios simulados describen esas entregas. Mostrar el estado que se compruebe el día de la defensa. |
| Notas técnicas de septiembre y octubre, capturas y paquetes de despliegue | Evidencia histórica y recursos de diagnóstico | Mantener aparte del repositorio. Los paquetes compilados, scripts de administración y registros privados no forman parte de la entrega. |

## Evidencia a reunir

1. **Análisis y relevamiento (1–5).** Explicar el circuito anterior y el propuesto con un pedido de dos unidades. Incorporar solo entrevistas, observaciones o comprobantes que existan, con datos sensibles ocultos. Las láminas 4 y 5 dan ejemplos. No implican por sí solas que haya que implementar correo, JWT o garantizar 99,9 % de disponibilidad.
2. **Diseño y planificación (6, 9–12).** Adjuntar el DER, una captura actual de Productos y otra del pedido parcial. Distinguir los hitos reales del cronograma orientativo de 16 semanas. Documentar responsables con los commits originales.
3. **Desarrollo (7).** Adjuntar resultados de pruebas, versiones y enlace al nuevo Git. Conservar acceso a los dos historiales anteriores para mostrar el proceso.
4. **Cierre (8, 13–14).** Reunir análisis, código, documentación técnica, manual, informe final y exposición. Ensayar la demo completa y llevar una alternativa simulada claramente identificada. La lámina 8 permite las dos modalidades.

## Verificación de la demo

| Acción en ambiente de prueba | Evidencia esperada |
| --- | --- |
| Abrir la aplicación, iniciar sesión y cerrar sesión | El perfil refleja la sede asignada y el cierre restringe el acceso. |
| Consultar salud, catálogo y registros propios | La API informa si MySQL está listo. Se puede explicar el origen de cada cantidad. |
| Revisar un PDF de dos unidades, confirmar referencia y producto | El pedido se crea pendiente. La extracción sola no registra mercadería. |
| Leer el primer serial, repetirlo y leer el segundo | Parcial, repetición sin sumar unidades y recibido. Verificar movimientos y stock. |
| Cambiar de sede con administrador y repetir con operador | El armado anterior se limpia. Verificar los límites de consulta de cada perfil en la API y la interfaz. |
| Pedir una cotización y hacer una consulta al asistente | Distinguir precios e IVA, compatibilidad pendiente, fuentes y ausencia de reserva de stock. |

Usar usuarios y mercadería de prueba. No registrar pedidos ficticios en la base operativa. Guardar fecha, entorno, resultado y captura sin datos personales por cada caso.
