# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

**Proyecto Integrador III** · Tecnológico Nacional de México · Ingeniería Informática, 3.er semestre

| Asignatura | Clave |
|---|---|
| Estructura de Datos | AED-1026 |
| Fundamentos de Ingeniería de Software | IFE-1015 |

## Autores

| Integrante | Rol |
|---|---|
| **Celeste Anyelique Garza Mauricio** | Integrante B |
| **Rosembert Jared Ortiz Reyes** | Integrante A |

> Rol A: Arquitectura, algoritmos de ruteo y gestión. Rol B: Gestión de datos, despacho y aseguramiento de calidad. Indiquen aquí quién tomó cada rol.

---

## Descripción

Aplicación de escritorio (Windows Forms, C# sobre **.NET 10**) para administrar envíos de paquetería: recepción de pedidos, despacho priorizado (express antes que estándar), auditoría con reversión de operaciones, catálogo indexado de paquetes, cálculo de rutas óptimas sobre una red de distribución y ordenamiento masivo con pruebas de rendimiento.

**Todas las estructuras de datos y algoritmos están implementados desde cero.** No se usan `List`, `Stack`, `Queue`, `Dictionary` ni `PriorityQueue` en las estructuras ni en los servicios; sólo arreglos y clases propias. Los controles de WinForms se usan únicamente para mostrar datos. El proyecto no tiene paquetes de terceros (xUnit se usa sólo en el proyecto de pruebas).

## Contenido por fase

| Fase | Contenido | Archivos principales |
|---|---|---|
| 2 | Arquitectura, interfaces abstractas, TDAs de nodos, aristas y flota, paquetes/clientes/pedidos, buffers de recepción estático y dinámico | `Abstractions/`, `Models/`, `CircularBuffer.cs`, `StaticBuffer.cs`, `DynamicBuffer.cs` |
| 3 | Cola de prioridad (montículo binario), pila de auditoría con deshacer, asignación de carga a vehículos | `BinaryHeapPriorityQueue.cs`, `LinkedStack.cs`, `AuditLog.cs`, `DispatchService.cs` |
| 4 | Índice de paquetes por número de guía (ABB y tabla hash con encadenamiento), búsqueda secuencial de referencia y benchmark | `BinarySearchTree.cs`, `ChainedHashTable.cs`, `SequentialIndex.cs`, `PackageCatalog.cs`, `SearchBenchmark.cs` |
| 5 | Grafo ponderado, Dijkstra con heap propio, reconstrucción recursiva del camino mínimo, hoja de ruta, traza paso a paso y mapa de red | `DistributionNetwork.cs`, `DijkstraRouter.cs`, `PathReconstructor.cs`, `RouteSheetBuilder.cs`, `NetworkMapPanel.cs` |
| 6 | QuickSort (mediana de tres, recursión sobre la partición menor, inserción en particiones pequeñas), MergeSort e InsertionSort de referencia, comparadores por peso / C.P. / urgencia, benchmark con 10,000, 50,000 y 100,000 paquetes | `QuickSorter.cs`, `MergeSorter.cs`, `InsertionSorter.cs`, `PackageComparers.cs`, `SortBenchmark.cs`, `SortBenchmarkChart.cs` |
| 7 | Pruebas unitarias y de integración (xUnit), refactorización SOLID, validación de entradas, CI en GitHub Actions | `LogisticsSystem.Tests/`, `.github/workflows/ci.yml` |

## Estructuras de datos y complejidad

| Estructura / algoritmo | Uso en el sistema | Complejidad |
|---|---|---|
| Buffer circular estático / dinámico | Recepción de pedidos (FIFO) | Insertar y extraer O(1); el dinámico crece de forma amortizada |
| Montículo binario (cola de prioridad) | Despacho: express primero, luego FIFO | Enqueue / Dequeue O(log n), Peek O(1) |
| Pila enlazada | Auditoría y deshacer (LIFO), carga de vehículos | Push / Pop O(1) |
| Árbol binario de búsqueda | Índice de guías | Promedio O(log n); peor caso O(n) si se inserta ordenado |
| Tabla hash con encadenamiento | Índice de guías y de clientes; hash propio tipo djb2, factor de carga máx. 0.75 con rehash | Promedio O(1) |
| Búsqueda secuencial | Línea base para comparar | O(n) |
| Grafo ponderado | Red: almacén central, centros de acopio y domicilios | Almacenamiento O(V + E) |
| Dijkstra con heap propio | Ruta óptima de entrega | O((V + E) log V) |
| QuickSort | Ordenamiento masivo de paquetes | Promedio O(n log n); peor caso O(n²) mitigado con mediana de tres |
| MergeSort | Referencia estable | O(n log n), espacio extra O(n) |
| InsertionSort | Referencia | O(n²) |

## Arquitectura

Capas, de arriba hacia abajo:

```
Forms (interfaz)  ->  Services (casos de uso)  ->  Models (dominio)  ->  DataStructures / Abstractions (TDAs propios)
```

Las interfaces (`IIndex`, `IPriorityQueue`, `IStack`, `IReceivingBuffer`, `IRouteFinder`, `ISortAlgorithm`) permiten intercambiar implementaciones, por ejemplo ABB por tabla hash, o inyectar la cola de prioridad en `DispatchService`.

## Estructura del repositorio

```
LogisticsSystem.sln
LogisticsSystem/            Aplicación
  Abstractions/             Interfaces de los TDAs
  DataStructures/           Estructuras implementadas desde cero
  Models/                   Entidades del dominio (Package, Order, Customer, Vehicle, ...)
  Services/                 Lógica de negocio (despacho, ruteo, ordenamiento, benchmarks)
  Forms/                    Interfaz Windows Forms
LogisticsSystem.Tests/      Pruebas xUnit (DataStructures, Models, Services, Integration)
.github/workflows/ci.yml    Compilación y pruebas en cada push
```

## Uso de la aplicación

1. **Recepción:** registre clientes, agregue paquetes a un borrador y cree el pedido. Elija buffer estático o dinámico (debe estar vacío para cambiarlo).
2. **Despacho:** libere el buffer, despache el siguiente pedido (express primero, luego FIFO), cancele, marque como entregado o deshaga la última operación.
3. **Catálogo:** busque, elimine o actualice paquetes por guía; alterne entre ABB y tabla hash; genere datos de demostración y ejecute el benchmark de búsqueda (10,000, 50,000 y 100,000 elementos).
4. **Red:** agregue nodos, caminos y vehículos.
5. **Rutas:** elija origen y destino (y opcionalmente un vehículo) y pulse *Calcular ruta óptima*. Se muestra el mapa con la ruta en rojo, la hoja de ruta (exportable a `.txt`), la traza paso a paso de Dijkstra y la tabla de distancias mínimas. Si el destino es inalcanzable, la aplicación lo indica sin fallar.
6. **Ordenamiento:** elija criterio (peso, C.P. o urgencia) y algoritmo, y pulse *Ordenar catálogo* (genere antes paquetes de demostración en el Catálogo). *Ejecutar prueba* compara QuickSort, MergeSort e InsertionSort con 10,000, 50,000 y 100,000 paquetes, grafica contra las curvas teóricas (escala log-log) y exporta a CSV.
