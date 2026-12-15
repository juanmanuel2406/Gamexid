# Versiones de origen

El repositorio unificado parte de una copia de los archivos versionados de las dos ramas principales. Los repositorios anteriores conservan su historia. El primer commit local registra el punto de partida y los siguientes separan pruebas, cambios del backend y documentación.

| Componente | Código de origen | Comparación previa a los cambios |
| --- | --- | --- |
| Backend | [090103f](https://github.com/juanmanuel2406/Gamexid-Back/commit/090103f1d356d2af605defe7949e03a4f6c28f9a) | 73 archivos versionados y un perfil adicional de desarrollo en Gamexid.Access/Properties/launchSettings.json |
| Frontend | [e076830](https://github.com/juanmanuel2406/Gamexid-Front/commit/e07683092d51b97a99733106127514a3208350c8) | 93 archivos versionados. La rama local feature/products-module y main en front20 apuntaban al mismo commit. |

La comparación de contenido normalizó los saltos de línea y omitió dependencias instaladas, cachés, compilaciones y salidas de pruebas.

| Carpeta de presentación | Iguales | Distintos en la misma ruta | Solo en esa copia | Solo en la versión vigente |
| --- | ---: | ---: | ---: | ---: |
| front | 14 | 52 | 10 | 27 |
| front16 | 19 | 51 | 8 | 23 |
| front20 | 93 | 0 | 0 | 0 |

**Precauciones para el archivo histórico**

- front20 es un árbol de trabajo vinculado a Gamexid-Front. El archivo .git contiene el vínculo y se excluyó del recuento. No borrar la carpeta como si fuera una copia independiente.
- front y front16 conservan pruebas de integración y presentación, notas y una implementación anterior del módulo de integración. Se retienen como antecedentes fuera de la versión consolidada.
- El backend tiene una rama experimental local con el commit 02ec796 sobre extracción de documentos mediante Gemini. La versión de entrega usa la rama principal. La extracción de PDF y el asistente son funciones distintas.
- En Presentación de Proyecto Final se encontraron herramientas, pruebas aisladas y paquetes de publicación del servidor. No se encontró allí una segunda solución completa de Gamexid. Los paquetes compilados no se mezclaron con los fuentes.
- Los repositorios originales siguen siendo necesarios para consultar los commits históricos, las ramas y los aportes previos a la unificación. No se cambió la publicación del VPS.
