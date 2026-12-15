# Manual de usuario · Complemento de diciembre

Las capturas se obtuvieron el 15 de diciembre con datos simulados en Edge. Los precios y las existencias se usan solo para explicar los pasos.

## Consultar existencias

Abrí **Productos → Inventario → Registros Gamexid**. Elegí la sede y buscá por nombre, EAN o serial. Desplegá el producto para comparar el stock de la sede con el total de la red.

![Una unidad en Morón y distribución por sede](capturas/stock-por-sede.png)

En el ejemplo hay una notebook en Morón. Al [consultar Belgrano desde el celular](capturas/stock-belgrano.png), el mismo modelo figura con cero unidades. Si la sede no responde, reintentá la consulta antes de informar disponibilidad.

## Recibir dos unidades del mismo modelo

Ejemplo para una base de prueba. El pedido tiene dos memorias iguales. Ambas cajas comparten EAN y sus seriales son distintos.

![Formulario de pedido a sucursal](capturas/nuevo-pedido.png)

1. Iniciá sesión, revisá la sede de trabajo y abrí Pedidos. Elegí Nuevo pedido, indicá la sucursal de destino y cargá el PDF y cotejá la referencia, el producto y la cantidad con el original. Si la lectura es incorrecta, corregila antes de confirmar.
2. Abrí el pedido pendiente. Identificá el renglón de las memorias y registrá el serial de la primera caja. El pedido debe indicar una unidad de dos y estado parcial.
3. Al repetir el serial en el mismo renglón, el contador queda igual. En un ingreso manual, un serial ya registrado produce un conflicto. Si aparece un aviso de duplicado, verificá si leíste la misma caja o el EAN. No inventes otro número. Si otra persona actualizó el pedido, recargalo antes de volver a escanear.
4. Registrá el serial de la segunda caja. Cuando todos los renglones estén completos, el pedido queda recibido. Comprobá los movimientos y buscá las unidades en los registros de GameX ID de esa sede.

El ingreso manual corresponde al depósito central. Evitá registrar dos veces la misma mercadería por circuitos diferentes.

## Preparar un presupuesto

1. Confirmá la sucursal antes de entrar en **Armá tu PC**. Un cambio de sede limpia la selección y los precios del armado.
2. Elegí procesador, motherboard y memoria. Agregá los demás componentes. Si una comprobación figura pendiente, revisá los datos del fabricante antes de prometer compatibilidad.
3. En **Resumen y presupuesto**, revisá cada cantidad y confirmá el IVA cuando falte. Calculá la cotización y verificá la sede, la fecha, el neto, el impuesto y la moneda.
4. Entregá el presupuesto después de comprobar los datos. Cotizar no descuenta ni reserva stock.

En este ejemplo se cotizó un único componente. El precio neto de $82.644,63 más $17.355,37 de IVA da un total de $100.000. El documento indica una vigencia de 15 minutos.

![Presupuesto de ejemplo con IVA desglosado](capturas/presupuesto.png)

## Preguntas frecuentes

**¿Por qué difiere el stock del portal del inventario?** El portal muestra información externa. Los registros de GameX ID reflejan las operaciones que se guardaron en el sistema.

**¿Qué hago si el asistente no responde?** Consultá directamente Productos o Pedidos. Si aparece un límite de consultas, esperá el plazo indicado. Verificá la fuente de cualquier especificación antes de recomendar un componente.

**¿Por qué desapareció el armado?** Verificá si cambió la sucursal. Las opciones y los precios pertenecen a la sede elegida.
