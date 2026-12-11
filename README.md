# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

**Tecnológico Nacional de México** · Informática, III semestre · **Proyecto Integrador III**

| Asignatura | Clave |
|---|---|
| Estructura de Datos | AED-1026 |
| Fundamentos / Ingeniería de Software | IFE-1015 |

## Autores

| Integrante | Enfoque | Responsabilidades |
|---|---|---|
| **CELESTE ANYELIQUE GARZA MAURICIO** | Gestión de datos, despacho y aseguramiento de calidad | Requerimientos, casos de uso, cola de prioridad, pila de auditoría, índices y pruebas |
| **ROSEMBERT JARED ORTIZ REYES** | Arquitectura, algoritmos de ruteo y gestión | Viabilidad, riesgos, cronograma, UML de clases, grafo y Dijkstra, benchmark y refactorización |

## Descripción

Aplicación de escritorio para administrar envíos de paquetería: recepción de pedidos, despacho priorizado, inventario y catálogo por número de guía, auditoría con reversión de operaciones, cálculo de rutas óptimas y pruebas comparativas de rendimiento.

Las estructuras de datos de la lógica del sistema (pila, montículo, árbol binario de búsqueda, tabla hash, buffers y grafo) están implementadas desde cero.

---

## Índice

**Parte I · Uso del proyecto**
1. [Inicio rápido](#1-inicio-rápido)
2. [Uso de la aplicación](#2-uso-de-la-aplicación)

**Parte II · Diseño y código**
3. [Requerimientos](#3-requerimientos)
4. [Arquitectura](#4-arquitectura)
5. [Documentación del código](#5-documentación-del-código)
6. [Estructuras de datos y complejidad](#6-estructuras-de-datos-y-análisis-de-complejidad)
7. [Trazas de algoritmos](#7-trazas-de-algoritmos)

**Parte III · Calidad y resultados**
8. [Plan de pruebas](#8-plan-de-pruebas)
9. [Benchmarks](#9-benchmarks)

**Parte IV · Gestión del proyecto**
10. [Estudio de viabilidad](#10-estudio-de-viabilidad)
11. [Matriz de riesgos](#11-matriz-de-riesgos)
12. [Cronograma (Gantt)](#12-cronograma-gantt)
13. [Casos de uso y diagrama de clases (UML)](#13-casos-de-uso-y-diagrama-de-clases-uml)
14. [Conclusiones](#14-conclusiones)

---

# Parte I · Uso del proyecto

## 1. Inicio rápido

### 1.1 Requisitos del sistema

| Elemento | Requisito |
|---|---|
| Sistema operativo | Windows (la interfaz usa Windows Forms) |
| SDK | .NET 10 |
| IDE (opcional) | Visual Studio 2026 con la carga de trabajo «Desarrollo de escritorio de .NET», o cualquier editor con la CLI de .NET |
| Control de versiones | Git (para clonar el repositorio) |

La aplicación no usa paquetes de terceros. Las pruebas usan xUnit y coverlet, que se descargan de NuGet al restaurar (requiere internet la primera vez).

### 1.2 Obtener el código

Clone el repositorio con `git clone` o descargue el ZIP desde GitHub y descomprímalo. Después abra una terminal en la carpeta que contiene `LogisticsSystem.sln`.

### 1.3 Compilar y ejecutar

**Desde la terminal**

```bash
dotnet --version                              # debe mostrar 10.x
dotnet restore LogisticsSystem.sln
dotnet build LogisticsSystem.sln
dotnet run --project LogisticsSystem
```

**Desde Visual Studio**

1. Abra `LogisticsSystem.sln`.
2. Establezca `LogisticsSystem` como proyecto de inicio.
3. Presione **F5** para ejecutar.

> Al compilar en Windows, el proyecto cierra automáticamente cualquier instancia abierta de `LogisticsSystem.exe` (destino `CerrarInstanciaAnterior` del `.csproj`). Los datos que no se hayan exportado se pierden.

### 1.4 Ejecutar las pruebas

```bash
dotnet test LogisticsSystem.sln
```

### 1.5 Integración continua

El flujo `.github/workflows/ci.yml` se ejecuta en cada *push* a `main`/`master` y en cada *pull request*. Corre en `windows-latest` (porque el proyecto apunta a `net10.0-windows`) y realiza:

1. Instalación de .NET 10.
2. Compilación en `Release`.
3. Pruebas unitarias y de integración con cobertura (`XPlat Code Coverage`).
4. Publicación de los resultados como artefacto (`test-results`).

---

## 2. Uso de la aplicación

La aplicación inicia **vacía**. Para cargar los datos de ejemplo, pulse **«Cargar datos JSON»** y seleccione `demo_data.json`.

### 2.1 Pestañas de la interfaz

| Pestaña | Qué se puede hacer |
|---|---|
| Recepción y Pedidos | Registrar clientes, agregar paquetes, crear pedidos y liberarlos a despacho |
| Despacho y Flota | Despachar el siguiente pedido, cancelar o deshacer la última acción |
| Rutas y Mapa | Calcular rutas, bloquear tramos, completar entregas y guardar la hoja de ruta |
| Inventario y Catálogo | Filtrar, ordenar, buscar, mover o eliminar paquetes y elegir ABB o hash |
| Red y Unidades | Agregar vehículos, caminos y nodos |
| Análisis de Rendimiento | Comparar búsqueda y ordenamiento con 10,000, 50,000 y 100,000 elementos |

### 2.2 Bloqueo de tramos

En **Rutas y Mapa** se selecciona un camino y se pulsa **«Bloquear tramo»** para simular un cierre vial.

- Dijkstra ignora los tramos bloqueados y la ruta activa se recalcula automáticamente.
- Si todos los accesos a un destino están cerrados, no se encuentra ruta.
- El mismo botón cambia a **«Desbloquear tramo»**, y **«Reabrir todas»** libera todos los caminos.

**Cómo funciona:** cada camino (`RoadEdge`) tiene la propiedad `IsBlocked`. Al bloquear un tramo se marca (en ambos sentidos si es de doble vía) y Dijkstra lo omite al revisar los vecinos. El camino no se elimina del grafo, por eso se puede reabrir.

**Ejemplo:** la ruta de N01 a N04 mide 12.7 km. Al bloquear el tramo N02–N04, cambia al camino directo de 14 km.

### 2.3 Filtros del inventario

En **Inventario y Catálogo → Inventario General** los filtros se pueden combinar:

| Filtro | Opciones |
|---|---|
| Estado | Todos, Recibido, En cola, En tránsito, Entregado, Cancelado |
| Servicio | Todos, Express, Estándar |
| Entregados | Casilla para mostrarlos u ocultarlos |

- Al elegir el estado «Entregado», la casilla de entregados se activa sola. Si se desmarca, el estado regresa a «Todos».
- **«Limpiar filtros»** restablece los valores iniciales.
- La tabla muestra como máximo 300 filas e indica cuántas coincidencias hay.

**Cómo funciona:** se recorren todos los paquetes y se revisa que cada uno cumpla a la vez con el estado, el servicio y la casilla de entregados. Las coincidencias se guardan en un `DynamicArray` propio.

Es una búsqueda lineal, O(n), porque el ABB y la tabla hash están indexados por número de guía, no por estado ni servicio.

> La información se mantiene en memoria: al cerrar la aplicación se pierden los cambios.

---

# Parte II · Diseño y código

## 3. Requerimientos

### 3.1 Requerimientos funcionales

| ID | Requerimiento |
|---|---|
| RF-01 | Registrar clientes con nombre, teléfono, dirección y zona (código postal) |
| RF-02 | Crear pedidos con uno o más paquetes y generar guías únicas |
| RF-03 | Recibir pedidos en un buffer estático o dinámico |
| RF-04 | Despachar los pedidos express antes que los estándar |
| RF-05 | Asignar la carga a vehículos según peso y volumen disponibles |
| RF-06 | Cancelar pedidos y completar entregas |
| RF-07 | Registrar operaciones y deshacer la última |
| RF-08 | Buscar, mover de ubicación y eliminar paquetes por guía |
| RF-09 | Administrar nodos, caminos y vehículos |
| RF-10 | Calcular rutas punto a punto con Dijkstra y generar la hoja de ruta |
| RF-11 | Calcular la ruta de reparto de un vehículo |
| RF-12 | Bloquear y reabrir tramos de la red, y recalcular la ruta activa |
| RF-13 | Ordenar paquetes por peso, código postal o urgencia |
| RF-14 | Medir el rendimiento de búsqueda y ordenamiento y exportar resultados |
| RF-15 | Cargar datos desde un archivo JSON |
| RF-16 | Filtrar el inventario por estado, servicio y paquetes entregados |

### 3.2 Requerimientos no funcionales

| ID | Requerimiento |
|---|---|
| RNF-01 | Estructuras de datos implementadas desde cero |
| RNF-02 | Búsqueda indexada en O(1) u O(log n) en promedio |
| RNF-03 | Ordenamiento en O(n log n) en promedio |
| RNF-04 | Entradas inválidas informadas sin cerrar la aplicación |
| RNF-05 | Código modular organizado por capas |

---

## 4. Arquitectura

El proyecto está organizado por capas: la interfaz usa los servicios, y estos trabajan con el modelo de dominio y las estructuras propias.

```mermaid
flowchart TD
    F[Forms: interfaz gráfica] --> S[Services: lógica y algoritmos]
    S --> M[Models: dominio logístico]
    S --> D[DataStructures: TDAs propios]
    S --> A[Abstractions: interfaces]
    D --> A
    M --> D
```

### 4.1 Estructura del repositorio

```text
LogisticsSystem.sln
├── LogisticsSystem/
│   ├── Abstractions/      Interfaces (pila, cola de prioridad, índice, buffer, ruteo, ordenamiento)
│   ├── DataStructures/    Implementaciones propias de los TDAs
│   ├── Models/            Paquetes, pedidos, clientes, vehículos, nodos y aristas
│   ├── Services/          Despacho, almacén, ruteo, ordenamiento y benchmarks
│   ├── Forms/             Interfaz Windows Forms
│   ├── Data/              demo_data.json
│   └── Program.cs         Punto de entrada
├── LogisticsSystem.Tests/ Pruebas unitarias y de integración
└── .github/workflows/     Compilación y pruebas automáticas (CI)
```

### 4.2 Principios de diseño (POO)

- **Abstracción:** los TDAs se definen mediante interfaces como `IStack<T>`, `IPriorityQueue<T>` e `IIndex<T>`.
- **Encapsulamiento:** los nodos y arreglos internos de las estructuras son privados.
- **Polimorfismo:** el catálogo puede usar un ABB o una tabla hash a través de la misma interfaz.
- **Responsabilidad única:** la interfaz, la lógica, el dominio y las estructuras están en capas separadas.
- **Excepciones:** las operaciones sobre estructuras vacías lanzan una excepción controlada.

### 4.3 Gestión de memoria

C# administra la memoria con un recolector de basura, por lo que no se libera manualmente. Las estructuras propias ayudan soltando las referencias que ya no usan: `Pop` desvincula el nodo y su dato, y `Dequeue` limpia la casilla del montículo. Los arreglos crecen cuando se llenan (por ejemplo, el montículo duplica su capacidad).

---

## 5. Documentación del código

Esta sección describe cada capa del proyecto: qué contiene, qué hace cada clase y cómo se conectan. Todo el código público tiene comentarios XML (`/// <summary>`), y el proyecto genera el archivo de documentación (`GenerateDocumentationFile`), por lo que IntelliSense muestra esas descripciones en el editor.

### 5.1 Mapa de dependencias entre servicios

```mermaid
flowchart LR
    MF[MainForm] --> DS[DispatchService]
    MF --> WS[WarehouseService]
    MF --> DP[DeliveryPlanner]
    MF --> DR[DijkstraRouter]
    DS --> WS
    DS --> VF[VehicleFleet]
    DS --> AL[AuditLog]
    DS --> PQ[IPriorityQueue&lt;Order&gt;]
    WS --> PC[PackageCatalog]
    WS --> RB[IReceivingBuffer&lt;Order&gt;]
    WS --> DN[DistributionNetwork]
    PC --> IX[IIndex&lt;Package&gt;]
    DP --> DN
    DP --> DR
    DR --> DN
    DR --> BH[BinaryHeapPriorityQueue]
    AL --> LS[LinkedStack]
```

### 5.2 Abstracciones (`Abstractions/`)

Contratos que desacoplan la lógica de las implementaciones concretas. Cambiar una estructura no requiere modificar los servicios.

| Interfaz | Propósito | Miembros principales | Implementaciones |
|---|---|---|---|
| `IStack<T>` | Pila LIFO | `Push`, `Pop`, `Peek`, `Clear`, `ToArray`, `Count`, `IsEmpty` | `LinkedStack<T>` |
| `IPriorityQueue<T>` | Cola de prioridad (sale primero el menor según `CompareTo`) | `Enqueue`, `Dequeue`, `Peek`, `Remove`, `Clear`, `ToSortedArray` | `BinaryHeapPriorityQueue<T>` |
| `IIndex<TValue>` | Índice clave/valor con claves de texto | `Insert`, `TryGet`, `Remove`, `ToArray`, `Comparisons`, `ResetComparisons` | `BinarySearchTree<T>`, `ChainedHashTable<T>`, `SequentialIndex<T>` |
| `IReceivingBuffer<T>` | Buffer FIFO de recepción | `TryEnqueue`, `Dequeue`, `Peek`, `Remove`, `ToArray`, `Capacity`, `IsFull`, `EstimatedMemoryBytes` | `StaticBuffer<T>`, `DynamicBuffer<T>` |
| `IRouteFinder` | Algoritmo de ruta más corta | `FindShortestPath(origen, destino, recordTrace)` | `DijkstraRouter` |
| `ISortAlgorithm` | Algoritmo de ordenamiento en memoria | `Sort<T>(T[], IComparer<T>)`, `Name`, `Complexity` | `QuickSorter`, `MergeSorter`, `HeapSorter` |

> `IIndex` expone el contador `Comparisons`: es la métrica empírica que usan las pruebas y el benchmark de búsqueda para comparar estructuras sin depender solo del tiempo.

### 5.3 Estructuras de datos (`DataStructures/`)

Todas están implementadas desde cero, sin usar `List<T>`, `Dictionary<,>`, `Stack<T>` ni `PriorityQueue<,>` de la biblioteca estándar.

| Clase | Implementa | Cómo funciona |
|---|---|---|
| `LinkedStack<T>` | `IStack<T>` | Lista enlazada simple con puntero al tope. `Push` y `Pop` son O(1). `Pop` desvincula el nodo para que el recolector lo libere. |
| `BinaryHeapPriorityQueue<T>` | `IPriorityQueue<T>` | Montículo binario mínimo sobre un arreglo que duplica su capacidad al llenarse. Incluye `Remove` de un elemento arbitrario (usado al cancelar y deshacer) y `ToSortedArray` sin alterar la cola. |
| `BinarySearchTree<T>` | `IIndex<T>` | ABB sin balanceo, ordenado por clave de texto. Expone `Height` para observar la degeneración con claves ordenadas. |
| `ChainedHashTable<T>` | `IIndex<T>` | Tabla hash con encadenamiento separado (101 cubetas iniciales). Hace *rehash* cuando el factor de carga supera 0.75. Expone `LoadFactor`, `CollisionCount`, `LongestChain` y `ComputeBucket`. |
| `SequentialIndex<T>` | `IIndex<T>` | Lista no ordenada con búsqueda lineal. Sirve como línea base en el benchmark de búsqueda. |
| `CircularBuffer<T>` | `IReceivingBuffer<T>` | Clase base abstracta: arreglo circular con índices de cabeza y cola, sin desplazar elementos. |
| `StaticBuffer<T>` | `CircularBuffer<T>` | Capacidad fija. Cuando se llena, `TryEnqueue` devuelve `false` (desbordamiento controlado). |
| `DynamicBuffer<T>` | `CircularBuffer<T>` | Duplica su capacidad al llenarse, hasta `MaxCapacity` (100,000 por omisión). |
| `DynamicArray<T>` | — | Arreglo redimensionable usado internamente (filtros, trazas, paradas de reparto). |
| `StructureExceptions.cs` | — | Excepciones propias (ver [5.9](#59-manejo-de-errores)). |

### 5.4 Modelo de dominio (`Models/`)

| Clase / tipo | Responsabilidad |
|---|---|
| `Customer` | Cliente: `Id`, `Name`, `Phone`, `Address`, `ZipCode`. Inmutable. |
| `PackageDraft` | *Record* con los datos capturados antes de generar la guía. `Validate()` rechaza peso ≤ 0 o > 1000 kg, medidas inválidas y códigos postales mal formados. |
| `Package` | Paquete con `TrackingNumber` único, dimensiones, `DestinationZip`, `Service`, `OrderId`, `Status` y `Location` (mutables). `VolumeCm3` se calcula con largo × ancho × alto. |
| `Order` | Pedido con uno o más paquetes. Implementa `IComparable<Order>` y define la prioridad de despacho (ver [5.4.1](#541-prioridad-de-despacho)). Totaliza peso y volumen y toma el servicio **Express** si algún paquete lo es. |
| `Vehicle` | Unidad de reparto con capacidad en kg y m³. Guarda sus pedidos en una pila de carga (LIFO). Métodos: `CanLoad`, `Load`, `Unload`, `RemoveDeliveredOrders`, `RestoreOrders`. |
| `VehicleFleet` | Flota como lista enlazada. `FindBestFit` aplica *best-fit* (ver [5.4.2](#542-asignación-de-vehículo-best-fit)). |
| `DistributionNode` | Vértice del grafo con `Index`, `Code` (N01, N02…), `Type`, `ZipCode` y lista de adyacencia enlazada (`AddEdge`, `FindEdgeTo`, `GetEdges`). `IsValidZip` exige 5 dígitos. |
| `RoadEdge` | Arista dirigida con `Target`, `DistanceKm`, `Next` e `IsBlocked`. |
| `RouteResult` | Resultado inmutable de una consulta de ruta: `Found`, `TotalKm`, `Path`, `Trace`, `DistanceTo(i)`, `PreviousOf(i)`. |
| `DijkstraStep` / `Relaxation` | Traza paso a paso: nodo cerrado, distancia y relajaciones evaluadas. |
| `RouteLeg` | Tramo de una hoja de ruta con distancia propia y acumulada. |
| `DeliveryPlan` / `DeliveryStop` | Plan de reparto de un vehículo: paradas en orden, tramos, paradas inalcanzables y paquetes sin zona. |
| `AuditEntry` | Registro de la pila de auditoría con lo necesario para revertir la operación (estado previo, vehículo, pedidos afectados). |
| `Enums.cs` | `ServiceType`, `ShipmentStatus`, `NodeType`, `OperationType`, `DispatchPriorityMode`. |

**Enumeraciones**

| Enum | Valores |
|---|---|
| `ServiceType` | `Standard`, `Express` |
| `ShipmentStatus` | `Received`, `Queued`, `Dispatched`, `Delivered`, `Cancelled` |
| `NodeType` | `CentralWarehouse`, `CollectionCenter`, `DeliveryAddress` |
| `OperationType` | `OrderRegistered`, `StatusChange`, `Dispatch`, `Cancellation`, `RouteCompleted` |
| `DispatchPriorityMode` | `ExpressThenFifo`, `ExpressThenLargestFirst` |

#### 5.4.1 Prioridad de despacho

`Order.CompareTo` decide quién sale primero del montículo. El pedido «menor» sale antes:

1. **Express** antes que Estándar.
2. Si el modo es `ExpressThenLargestFirst`: mayor volumen primero y, en empate, mayor peso.
3. Desempate final por `ArrivalSequence` (orden de llegada, FIFO).

El modo se controla con `Order.DispatchMode` y se cambia en caliente con `DispatchService.SetPriorityMode`, que reconstruye el montículo con el nuevo criterio.

#### 5.4.2 Asignación de vehículo (best-fit)

`VehicleFleet.FindBestFit(peso, volumen)` recorre la flota, descarta las unidades donde el pedido no cabe y elige la que **queda con menos espacio libre** (el menor margen relativo entre peso y volumen). Así se reservan las unidades grandes para cargas grandes. Si ninguna unidad sirve, devuelve `null`.

### 5.5 Servicios (`Services/`)

#### Recepción y catálogo

| Clase | Responsabilidad | Métodos clave |
|---|---|---|
| `WarehouseService` | Registro de clientes, creación de pedidos y buffer de recepción. Valida que cada paquete tenga cobertura en la red. | `RegisterCustomer`, `FindCustomer`, `CreateOrder`, `ConfigureBuffer`, `GenerateTrackingNumber`, `EnsureCovered`, `GetInventory` |
| `PackageCatalog` | Índice de paquetes por guía. Permite cambiar entre ABB y tabla hash en caliente y reindexa. | `Register`, `Find`, `Remove`, `UpdateLocation`, `SwitchTo`, `GetAll`, `DescribeStructure` |

`CreateOrder` valida todos los borradores y su cobertura **antes** de registrar nada. Si algo falla (datos inválidos, zona sin cobertura o buffer lleno), no queda ningún paquete a medias en el catálogo. Los identificadores siguen el formato `ORD-0001` y las guías `MX` + 10 dígitos.

#### Despacho y auditoría

| Clase | Responsabilidad | Métodos clave |
|---|---|---|
| `DispatchService` | Orquesta el ciclo de vida del pedido: buffer → cola de prioridad → vehículo → entrega. Registra cada operación en la auditoría. | `SubmitOrder`, `ReleaseAll`, `DispatchNext`, `Cancel`, `MarkDelivered`, `CompleteVehicleDelivery`, `Undo`, `SetPriorityMode` |
| `DispatchResult` / `DispatchOutcome` | Resultado de `DispatchNext`: `Dispatched`, `QueueEmpty` o `NoVehicleAvailable`. | — |
| `AuditLog` | Pila LIFO de `AuditEntry`. | `Record`, `Peek`, `Pop`, `GetHistoryNewestFirst` |

Propiedades de configuración de `DispatchService`:

| Propiedad | Efecto |
|---|---|
| `AutoRelease` | Si es `true` (por omisión), los pedidos nuevos pasan del buffer a la cola de inmediato. |
| `EnforceFleetCapacityOnSubmit` | Si es `true`, rechaza al registrar un pedido que no cabría ni en el vehículo más grande. La interfaz lo activa. |

**`DispatchNext` paso a paso:** consulta el pedido prioritario con `Peek` (sin extraerlo), busca vehículo con `FindBestFit`; solo si hay cupo lo extrae, lo carga, cambia su estado a `Dispatched` y registra la operación. Si no hay cupo, el pedido **sigue al frente de la cola**.

**`Undo` según el tipo de operación:**

| Operación registrada | Qué revierte |
|---|---|
| `OrderRegistered` | Quita el pedido del buffer o de la cola y elimina sus paquetes del catálogo |
| `StatusChange` | Cola → buffer, o entregado → en tránsito |
| `Dispatch` | Descarga el pedido del vehículo (LIFO) y lo devuelve a la cola |
| `Cancellation` | Devuelve el pedido a la estructura donde esperaba |
| `RouteCompleted` | Vuelve los pedidos a tránsito y los recarga en la unidad |

#### Red y ruteo

| Clase | Responsabilidad | Métodos clave |
|---|---|---|
| `DistributionNetwork` | Grafo con listas de adyacencia. Resuelve zonas por código postal y administra bloqueos. | `AddNode`, `AddRoad`, `FindByZip`, `HasCoverage`, `FindCentralWarehouse`, `SetRoadBlocked`, `IsRoadBlocked`, `CountBlockedRoads`, `UnblockAllRoads` |
| `DijkstraRouter` | Ruta más corta con montículo propio y eliminación perezosa de entradas obsoletas. Omite aristas bloqueadas. | `FindShortestPath` |
| `PathReconstructor` | Reconstruye el camino desde el arreglo de predecesores. Es recursivo hasta 1,000 nodos y usa un respaldo iterativo en rutas más largas. Rechaza ciclos e índices inválidos. | `Reconstruct` |
| `DeliveryPlanner` | Planifica el recorrido de un vehículo con una heurística voraz: desde el almacén central, visita siempre la zona pendiente más cercana. Los tramos entre paradas son mínimos exactos. | `Plan` |
| `RouteSheetBuilder` | Genera la hoja de ruta en texto plano y estima el tiempo a 40 km/h. | `BuildLegs`, `EstimateMinutes`, `Build`, `BuildDeliverySheet` |

**Cobertura:** una zona solo tiene servicio si algún nodo de la red tiene ese código postal. Los paquetes cuyo C.P. no coincide con ningún nodo quedan en `DeliveryPlan.PackagesWithoutZone`, y las zonas sin camino conectado en `UnreachableStops`.

#### Ordenamiento y mediciones

| Clase | Responsabilidad |
|---|---|
| `QuickSorter` | Partición de Hoare con pivote mediana de tres; usa inserción en particiones de 16 elementos o menos. Expone `MaxDepth`. |
| `MergeSorter` | Referencia estable, O(n) de memoria auxiliar. |
| `HeapSorter` | HeapSort in situ, O(1) de memoria extra. |
| `SortSupport` | Utilidades internas: `Swap`, `InsertionSortRange`, `IsSorted`. Visible para las pruebas mediante `InternalsVisibleTo`. |
| `PackageComparers` | Comparadores por `SortCriterion` (`Weight`, `ZipCode`, `Urgency`) con desempate por guía para obtener un orden total. |
| `CountingComparer<T>` | Decora un `IComparer<T>` y cuenta las comparaciones realizadas. |
| `SortBenchmark` | Mide QuickSort, MergeSort y HeapSort con tamaños oficiales (10,000, 50,000, 100,000); genera lotes reproducibles y exporta CSV. |
| `SearchBenchmark` | Compara búsqueda secuencial, ABB y tabla hash con guías únicas aleatorias. |

#### Datos de demostración

`DemoData` carga el archivo `Data/demo_data.json` (copiado junto al ejecutable al compilar).

| Método | Función |
|---|---|
| `Seed` | Carga vehículos, nodos, caminos y clientes |
| `SeedOrders` | Crea los pedidos del archivo y los envía por `DispatchService` |
| `RandomDraft`, `ShelfFor` | Generan paquetes de prueba y ubicaciones de estante (A-01-03) |

**Formato del JSON**

| Sección | Campos |
|---|---|
| `vehicles` | `plate`, `description`, `capacityKg`, `capacityM3` |
| `nodes` | `name`, `type` (`CentralWarehouse`, `CollectionCenter`, `DeliveryAddress`), `zipCode` |
| `roads` | `fromIndex`, `toIndex`, `distanceKm`, `twoWay` |
| `customers` | `name`, `phone`, `address`, `zipCode` |
| `orders` | `customerIndex` y `packages` (`weightKg`, `lengthCm`, `widthCm`, `heightCm`, `destinationZip`, `service`) |

Los índices de `roads` se refieren a la posición del nodo en `nodes` (base cero), y `customerIndex` a la posición del cliente en `customers`.

### 5.6 Interfaz gráfica (`Forms/`)

`MainForm` es una clase `partial` dividida por pestaña para que ningún archivo sea enorme. Cada botón llama a su acción a través de `Guard(...)`, que captura las excepciones y las muestra en la barra de estado, así la aplicación no se cierra ante entradas inválidas (RNF-04).

| Archivo | Contenido |
|---|---|
| `MainForm.cs` | Constructor, composición de servicios, navegación, carga del JSON, `Guard`, `RefreshAll` e indicadores (KPI) |
| `MainForm.Designer.cs` | Controles generados por el diseñador de Visual Studio (no editar a mano) |
| `MainForm.Events.cs` | Manejadores de eventos: cada uno delega en un método de las partes siguientes |
| `MainForm.Reception.cs` | Clientes, borrador de paquetes, creación de pedidos y buffer |
| `MainForm.Dispatch.cs` | Despachar, cancelar, deshacer y cambiar política de prioridad |
| `MainForm.Routes.cs` | Rutas, trazas, reparto, hoja de ruta, bloqueo y desbloqueo de tramos |
| `MainForm.Catalog.cs` | Inventario, filtros, búsqueda por guía, cambio de índice y benchmark de búsqueda |
| `MainForm.Sorting.cs` | Ordenamiento del catálogo y benchmark de ordenamiento con exportación CSV |
| `MainForm.Network.cs` | Alta de nodos, caminos y vehículos |
| `NetworkMapPanel.cs` | Control personalizado que dibuja el mapa de la red, resalta rutas y permite mover nodos con el mouse |
| `BenchmarkChart.cs`, `SortBenchmarkChart.cs` | Gráficas propias de los resultados de búsqueda y ordenamiento |
| `Ui.cs` | Funciones auxiliares para crear controles y convertir texto a número |

La interfaz **no contiene lógica de negocio**: solo lee los servicios y muestra el resultado.

### 5.7 Flujos principales

**Del pedido a la entrega**

```mermaid
sequenceDiagram
    actor Op as Operador
    participant UI as MainForm
    participant DS as DispatchService
    participant WS as WarehouseService
    participant PQ as Cola de prioridad
    participant V as Vehicle
    participant AL as AuditLog

    Op->>UI: Crear pedido
    UI->>DS: SubmitOrder(cliente, borradores)
    DS->>WS: CreateOrder (valida, genera guías, indexa)
    WS-->>DS: Order (estado Received, en el buffer)
    DS->>AL: Record(OrderRegistered)
    DS->>PQ: Enqueue (si AutoRelease)
    Op->>UI: Despachar siguiente
    UI->>DS: DispatchNext()
    DS->>PQ: Peek()
    DS->>V: FindBestFit y Load
    DS->>PQ: Dequeue()
    DS->>AL: Record(Dispatch)
    Op->>UI: Completar entrega
    UI->>DS: CompleteVehicleDelivery(vehículo)
    DS->>AL: Record(RouteCompleted)
    Op->>UI: Deshacer
    UI->>DS: Undo()
    DS->>AL: Pop() y revertir
```

**Ciclo de vida del estado de un pedido**

```mermaid
stateDiagram-v2
    [*] --> Received: CreateOrder
    Received --> Queued: ReleaseAll / AutoRelease
    Queued --> Dispatched: DispatchNext
    Dispatched --> Delivered: CompleteVehicleDelivery
    Received --> Cancelled: Cancel
    Queued --> Cancelled: Cancel
    Queued --> Received: Undo
    Dispatched --> Queued: Undo
    Delivered --> Dispatched: Undo
    Cancelled --> Received: Undo
    Cancelled --> Queued: Undo
```

### 5.8 Ejemplo de uso desde código

Así se arma el sistema sin la interfaz (es la misma composición que usa `MainForm` y las pruebas):

```csharp
using LogisticsSystem.Models;
using LogisticsSystem.Services;

// 1. Composición de servicios
var network   = new DistributionNetwork();
var catalog   = new PackageCatalog(IndexKind.HashTable);
var fleet     = new VehicleFleet();
var warehouse = new WarehouseService(catalog, staticBufferCapacity: 10, network);
var dispatch  = new DispatchService(warehouse, fleet) { EnforceFleetCapacityOnSubmit = true };
var router    = new DijkstraRouter(network);
var planner   = new DeliveryPlanner(network, router);

// 2. Datos de ejemplo (vehículos, red y clientes) desde el JSON
DemoData.Seed(warehouse, fleet, network);

// 3. Crear un pedido con un paquete Express
Customer cliente = warehouse.GetCustomers()[0];
var borrador = new PackageDraft(WeightKg: 12.5, LengthCm: 40, WidthCm: 30, HeightCm: 20,
                                DestinationZip: "25000", Service: ServiceType.Express);
Order pedido = dispatch.SubmitOrder(cliente, new[] { borrador });

// 4. Despachar, planificar el reparto y calcular una ruta puntual
DispatchResult resultado = dispatch.DispatchNext();
DeliveryPlan plan = planner.Plan(resultado.Vehicle!);
RouteResult ruta  = router.FindShortestPath(originIndex: 0, destinationIndex: 5);

Console.WriteLine($"{ruta.TotalKm} km, {RouteSheetBuilder.EstimateMinutes(ruta.TotalKm):0} min");

// 5. Deshacer la última operación
dispatch.Undo();
```

### 5.9 Manejo de errores

| Excepción | Cuándo se lanza |
|---|---|
| `EmptyStructureException` | `Pop`, `Peek` o `Dequeue` sobre una estructura vacía |
| `StructureFullException` | Se intenta crear un pedido con el buffer de recepción lleno |
| `DuplicateKeyException` | Se inserta una guía que ya existe en el índice |
| `ArgumentException` | Borrador de paquete inválido (peso, medidas o C.P.) o pedido sin paquetes |
| `ArgumentNullException` | Argumentos nulos en servicios y estructuras |
| `ArgumentOutOfRangeException` | Índices de nodo inexistentes en `FindShortestPath` |
| `InvalidOperationException` | La red no tiene almacén central al planificar un reparto, o se detecta un ciclo en los predecesores |

Una ruta inexistente **no** lanza excepción: `RouteResult.Found` es `false`. Un despacho sin cupo tampoco: devuelve `DispatchOutcome.NoVehicleAvailable`.

### 5.10 Convenciones y cómo extender el sistema

- **Documentación:** todo miembro público lleva comentario XML en español. El aviso CS1591 está desactivado para no bloquear la compilación, pero se recomienda mantener la convención.
- **Inmutabilidad:** los modelos exponen solo propiedades de lectura salvo el estado (`Status`, `Location`, `IsBlocked`). Las colecciones se devuelven como copias (`GetPackages()`, `ToArray()`).
- **Nullable activado:** `Nullable` está habilitado en el proyecto, y los métodos de búsqueda devuelven `null` o usan `TryGet` cuando no hay resultado.

**Agregar un nuevo índice** (por ejemplo, un AVL):

1. Crear la clase en `DataStructures/` implementando `IIndex<T>`.
2. Agregar el valor al enum `IndexKind`.
3. Crear la instancia en el `switch` de `PackageCatalog`.
4. Agregar pruebas en `LogisticsSystem.Tests/DataStructures/IndexTests.cs`.

**Agregar un algoritmo de ordenamiento:**

1. Implementar `ISortAlgorithm` en `Services/`.
2. Añadirlo al selector de `MainForm.Sorting.cs` (`CreateSelectedSorter`) y, si se desea, a `SortBenchmark`.

**Agregar un criterio de ordenamiento:** añadir el valor a `SortCriterion` y su comparador en `PackageComparers`.

**Agregar una política de prioridad:** añadir el valor a `DispatchPriorityMode` y su regla en `Order.CompareTo`.

---

## 6. Estructuras de datos y análisis de complejidad

| Componente | Uso en el sistema | Tiempo | Espacio |
|---|---|---|---|
| Buffer circular estático / dinámico | Recepción FIFO sin desplazar elementos | Insertar y extraer O(1) (amortizado al crecer) | O(capacidad) |
| Montículo binario | Cola de prioridad de despacho; siempre expone el pedido prioritario | Insertar/extraer O(log n); consultar O(1) | O(n) |
| Pila enlazada | Historial para deshacer (orden LIFO) | Push/Pop O(1) | O(n) |
| Árbol binario de búsqueda | Índice alternativo por guía | Promedio O(log n); peor O(n) | O(n) |
| Tabla hash (encadenamiento) | Índice por guía; rehash con factor > 0.75 | Promedio O(1); peor O(n) | O(n + m) |
| Grafo con listas de adyacencia | Red de distribución (pocas aristas) | Recorrer vecinos O(grado) | O(V + E) |
| Dijkstra con heap propio | Ruta más corta (distancias positivas) | O((V + E) log V) | O(V + E) |
| QuickSort | Rápido en memoria; usa inserción en particiones de 16 elementos o menos | Promedio O(n log n); peor O(n²) | Pila O(log n) |
| MergeSort | Referencia estable | O(n log n) | O(n) |
| HeapSort | Garantía en el peor caso | O(n log n) | O(1) |

---

## 7. Trazas de algoritmos

### 7.1 Dijkstra: de N01 a N05

Ejecutada con los datos de `demo_data.json`.

| Paso | Nodo cerrado | Distancia (km) | Relajaciones (* = mejora) | Cola |
|---|---|---|---|---|
| 1 | N01 | 0 | N04:14*, N03:21*, N02:8.5* | N02(8.5), N04(14), N03(21) |
| 2 | N02 | 8.5 | N05:15.3*, N04:12.7* | N04(12.7), N05(15.3), N03(21) |
| 3 | N04 | 12.7 | N05:15.8 | N05(15.3), N03(21) |
| 4 | N05 | 15.3 | N03:27.3 | N03(21) |
| 5 | N03 | 21 | N06:26.5* | N06(26.5) |
| 6 | N06 | 26.5 | — | vacía |

**Camino mínimo:** N01 → N02 → N05 = **15.3 km**. Se reconstruye de forma recursiva a partir de los predecesores.

### 7.2 Árbol binario de búsqueda (ejemplo ilustrativo)

Al insertar las claves 50, 30, 70, 20 y 40:

```mermaid
flowchart TD
    A((50)) --> B((30))
    A --> C((70))
    B --> D((20))
    B --> E((40))
```

Buscar 40: `40 < 50` (izquierda), `40 > 30` (derecha), `40 = 40` (encontrado). Se visitan 3 nodos.

### 7.3 Tabla hash

Función tipo djb2: `h = 5381`; por cada carácter, `h = (h × 33) XOR c`; cubeta = `h mod m`. Con enteros de 32 bits, la guía `MX1234567890` y `m = 101` dan la cubeta **56**. Las colisiones se agregan a la lista de esa cubeta.

---

# Parte III · Calidad y resultados

## 8. Plan de pruebas

La suite en `LogisticsSystem.Tests/` contiene pruebas unitarias y de integración (229 atributos `Fact`/`Theory`). Se ejecuta con `dotnet test LogisticsSystem.sln`.

### 8.1 Organización de la suite

| Carpeta | Archivo | Qué cubre |
|---|---|---|
| `DataStructures/` | `LinearStructuresTests.cs` | Pila, montículo, buffers y arreglo dinámico |
| `DataStructures/` | `IndexTests.cs` | ABB, tabla hash e índice secuencial |
| `Models/` | `ModelTests.cs` | Validación de borradores, pedidos, vehículos, flota, nodos y aristas |
| `Services/` | `WarehouseAndDispatchTests.cs` | Recepción, catálogo, despacho, cancelación y deshacer |
| `Services/` | `RoutingTests.cs` | Dijkstra, bloqueos, reparto, reconstrucción de caminos y hoja de ruta |
| `Services/` | `SortingAndBenchmarkTests.cs` | Algoritmos de ordenamiento, comparadores y benchmarks |
| `Integration/` | `EndToEndTests.cs`, `ParcelCompanyFlowTests.cs` | Flujos completos de paquetería |
| `Support/` | `TestSupport.cs` | Entorno de pruebas compartido (flota, servicios y datos de apoyo) |

### 8.2 Casos de prueba principales

| ID | Tipo | Caso | Resultado esperado | Resultado obtenido |
|---|---|---|---|---|
| CP-01 | Unitaria | `Pop` en pila vacía | `EmptyStructureException` | Aprobada |
| CP-02 | Unitaria | `Dequeue` en cola vacía | `EmptyStructureException` | Aprobada |
| CP-03 | Unitaria | Buffer estático lleno | Rechaza el elemento sin fallar | Aprobada |
| CP-04 | Unitaria | Colisiones en tabla hash | Se encadenan y se pueden eliminar | Aprobada |
| CP-05 | Unitaria | Claves ordenadas en ABB | Degenera sin desbordamiento | Aprobada |
| CP-06 | Unitaria | Ruta N01 → N05 | N01 → N02 → N05, 15.3 km | Aprobada (15.3 km) |
| CP-07 | Unitaria | Nodo aislado (grafo no conexo) | Informa que no hay ruta | Aprobada |
| CP-08 | Unitaria | Ciclo en predecesores | Excepción controlada | Aprobada |
| CP-09 | Integración | Pedido, despacho, ruta, entrega y deshacer | Estados consistentes | Aprobada |
| CP-10 | Integración | Zona sin cobertura | Pedido rechazado y nada registrado | Aprobada |
| CP-11 | Estrés | Muchos pedidos por todo el flujo | Sin errores | Aprobada |
| CP-12 | Unitaria | Tramo bloqueado | Dijkstra encuentra una ruta alterna | Por ejecutar |
| CP-13 | Unitaria | Todos los accesos bloqueados | Informa que no hay ruta | Por ejecutar |
| CP-14 | Unitaria | Reabrir tramos | Se recupera la ruta mínima original | Por ejecutar |

---

## 9. Benchmarks

> Tiempos medidos en Windows x64 (NT 10.0.26300.0), runtime .NET 10.0.13, 16 procesadores lógicos y 15.2 GB de memoria disponible para el runtime. Cambian según el equipo.

Los benchmarks se pueden repetir desde la pestaña **Análisis de Rendimiento**; el de ordenamiento permite exportar los resultados a CSV.

### 9.1 Ordenamiento por peso (semilla 2026, mediana de 5 repeticiones)

| N | QuickSort ms | MergeSort ms | HeapSort ms | Comparaciones Quick / Merge / Heap |
|---|---|---|---|---|
| 10,000 | 4.113 | 4.400 | 2.536 | 147,308 / 126,588 / 235,191 |
| 50,000 | 30.471 | 10.646 | 17.310 | 872,211 / 747,387 / 1,409,797 |
| 100,000 | 24.241 | 31.619 | 52.669 | 1,846,155 / 1,594,582 / 3,019,968 |

```mermaid
xychart-beta
    title "QuickSort: comparaciones reales (barras) y n log2 n (línea), en miles"
    x-axis ["10k", "50k", "100k"]
    y-axis "Miles" 0 --> 2000
    bar [147, 872, 1846]
    line [133, 780, 1661]
```

Al multiplicar N por 10, las comparaciones de QuickSort crecen unas 12.5 veces, cerca de las 12.5 que predice n log n. Un algoritmo O(n²) crecería unas 100 veces.

### 9.2 Búsqueda (5,000 consultas)

| N | Secuencial µs | ABB µs | Hash µs | Comparaciones Sec. / ABB / Hash |
|---|---|---|---|---|
| 10,000 | 26.922 | 0.144 | 0.024 | 4,924 / 15.8 / 1.37 |
| 50,000 | 132.192 | 0.231 | 0.026 | 25,243 / 19.5 / 1.23 |
| 100,000 | 282.241 | 0.365 | 0.036 | 50,558 / 20.3 / 1.22 |

La búsqueda secuencial crece de forma lineal, el ABB de forma logarítmica y la tabla hash se mantiene en poco más de una comparación.

---

# Parte IV · Gestión del proyecto

## 10. Estudio de viabilidad

| Dimensión | Análisis | Dictamen |
|---|---|---|
| Técnica | C# y .NET 10 son gratuitos y maduros. El alcance usa temas del semestre y no requiere servidor ni base de datos. | Viable |
| Operativa | La interfaz sigue el flujo del almacén (recepción, despacho, ruta). Se estima una capacitación corta, de unas 2 horas. | Viable |
| Económica | Sin costo de licencias para uso académico. El costo principal es el tiempo de desarrollo. | Viable |
| Legal | Se manejan nombre, teléfono y dirección de clientes. En producción se debe cumplir la Ley Federal de Protección de Datos Personales en Posesión de los Particulares. Las pruebas deben usar datos ficticios. | Viable con condiciones |

**Limitación:** la información se mantiene en memoria. Para operar en una empresa real se necesitaría persistencia.

### 10.1 Análisis costo/beneficio (estimado)

> Las cifras son supuestos para el ejercicio académico y deben ajustarse.

| Costo inicial | Cálculo | MXN |
|---|---|---|
| Desarrollo | 2 personas × 120 h × $80/h | 19,200 |
| Equipo (depreciación) | 2 equipos × $1,000 | 2,000 |
| Internet y energía | 3 meses × $600 | 1,800 |
| Licencias | Herramientas gratuitas | 0 |
| **Total** | | **23,000** |

| Beneficio anual supuesto | Cálculo | MXN |
|---|---|---|
| Combustible por mejores rutas | 10 km/día × 300 días × $4/km | 12,000 |
| Ahorro en captura y búsqueda | 0.5 h/día × 300 días × $60/h | 9,000 |
| **Total** | | **21,000** |

- **Relación beneficio/costo (año 1):** 21,000 / 23,000 = **0.91**
- **Recuperación de la inversión:** aproximadamente **13 meses**
- **Relación a 2 años, sin mantenimiento ni tasa de descuento:** 42,000 / 23,000 = **1.83**

---

## 11. Matriz de riesgos

Probabilidad (P) e impacto (I) van de 1 a 5. Severidad = P × I: baja (1–6), media (7–12), alta (13–25).

| ID | Tipo | Riesgo | P | I | P×I | Nivel | Mitigación | Contingencia |
|---|---|---|---|---|---|---|---|---|
| R1 | Tecnológico | Errores en punteros/referencias de estructuras propias | 4 | 4 | 16 | Alta | Pruebas de casos límite | Volver al último commit estable |
| R2 | Operativo | Atraso del cronograma | 3 | 5 | 15 | Alta | Revisión semanal de avance | Priorizar los criterios de la rúbrica |
| R3 | Operativo | Aportaciones desiguales en commits | 3 | 4 | 12 | Media | Ramas y commits por integrante | Redistribuir tareas pendientes |
| R4 | Tecnológico | ABB degenerado por claves ordenadas | 3 | 3 | 9 | Media | Usar tabla hash por defecto | Evaluar un árbol AVL |
| R5 | Tecnológico | Pérdida de datos al cerrar la aplicación | 5 | 2 | 10 | Media | Datos de demostración reproducibles | Agregar persistencia |
| R6 | Tecnológico | Aplicación limitada a Windows | 2 | 3 | 6 | Baja | Probar en el equipo de la demostración | Tener un segundo equipo |
| R7 | Operativo | Fallo en la grabación del video | 2 | 4 | 8 | Media | Prueba previa de audio y cámara | Grabar con anticipación |

---

## 12. Cronograma (Gantt)

> Fechas propuestas. Ajústenlas a las fechas reales de trabajo.

```mermaid
gantt
    title Plan del proyecto
    dateFormat YYYY-MM-DD
    section Gestión
    F1 Viabilidad y requisitos (A y B) :f1, 2026-08-31, 2w
    section Desarrollo
    F2 Arquitectura y TDAs (A y B)     :f2, after f1, 2w
    F3 Cola y pila (B, integra A)      :f3, after f2, 2w
    F4 Índices (B) y rendimiento (A)   :f4, after f3, 2w
    F5 Grafo y Dijkstra (A y B)        :f5, after f4, 2w
    F6 Ordenamiento (A y B)            :f6, after f5, 2w
    section Cierre
    F7 Pruebas y refactorización       :f7, after f6, 2w
    Reporte y video                    :f8, after f7, 1w
```

---

## 13. Casos de uso y diagrama de clases (UML)

### 13.1 Casos de uso

```mermaid
flowchart LR
    O([Operador])
    subgraph Sistema
      U1((Registrar cliente))
      U2((Crear pedido))
      U3((Despachar pedido))
      U4((Cancelar o deshacer))
      U5((Buscar paquete))
      U6((Calcular ruta))
      U7((Confirmar entrega))
    end
    O --- U1
    O --- U2
    O --- U3
    O --- U4
    O --- U5
    O --- U6
    O --- U7
```

### 13.2 Especificación de escenarios principales

| Caso | Precondición | Flujo principal | Flujo alterno | Postcondición |
|---|---|---|---|---|
| Crear pedido | Cliente registrado en zona cubierta | Capturar paquetes, validar y confirmar | Datos inválidos o buffer lleno: se rechaza | Pedido en cola y paquetes indexados |
| Despachar | Cola con pedidos | Consultar el prioritario, elegir vehículo y cargar | Sin cupo: el pedido sigue al inicio de la cola | Pedido en tránsito |
| Deshacer | Pila de auditoría con entradas | Leer el tope, revertir y extraer | No reversible: la entrada se conserva | Estado anterior restaurado |
| Calcular ruta | Red con nodos | Elegir origen y destino y ejecutar Dijkstra | Destino inalcanzable: se avisa | Ruta y hoja de ruta visibles |

### 13.3 Diagrama de clases

```mermaid
classDiagram
    class Order {+Id +Service +Status +CompareTo()}
    class Package {+TrackingNumber +WeightKg +DestinationZip}
    class Customer {+Id +Name +ZipCode}
    class Vehicle {+Plate +CapacityKg +Load() +Unload()}
    class VehicleFleet {+Add() +FindBestFit()}
    class WarehouseService {+CreateOrder() +RegisterCustomer()}
    class DispatchService {+SubmitOrder() +DispatchNext() +Undo()}
    class PackageCatalog {+Register() +Find() +SwitchTo()}
    class DistributionNetwork {+AddNode() +AddRoad()}
    class DistributionNode {+Code +AddEdge()}
    class RoadEdge {+DistanceKm}
    class DijkstraRouter {+FindShortestPath()}
    class IPriorityQueue~T~ {<<interface>>}
    class IStack~T~ {<<interface>>}
    class IIndex~T~ {<<interface>>}
    class IRouteFinder {<<interface>>}

    Customer "1" <-- "*" Order
    Order "1" *-- "1..*" Package
    VehicleFleet o-- Vehicle
    Vehicle o-- Order
    DispatchService --> WarehouseService
    DispatchService --> VehicleFleet
    DispatchService --> IPriorityQueue
    WarehouseService --> PackageCatalog
    PackageCatalog --> IIndex
    DistributionNetwork *-- DistributionNode
    DistributionNode *-- RoadEdge
    IRouteFinder <|.. DijkstraRouter
    DijkstraRouter --> DistributionNetwork
    IIndex <|.. BinarySearchTree
    IIndex <|.. ChainedHashTable
    IPriorityQueue <|.. BinaryHeapPriorityQueue
    IStack <|.. LinkedStack
```

---

## 14. Conclusiones

El proyecto integra Estructura de Datos e Ingeniería de Software en un problema de logística. Las mediciones muestran que elegir bien la estructura reduce de forma importante el costo de búsqueda, y la separación por capas facilita probar y mantener cada parte del sistema por separado.

Como trabajo a futuro se propone agregar persistencia de datos y evaluar un árbol balanceado (AVL) para el índice ordenado.

