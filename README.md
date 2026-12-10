# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

**Tecnológico Nacional de México** · Informática, III semestre · **Proyecto Integrador III**

| Asignatura | Clave |
|---|---|
| Estructura de Datos | AED-1026 |
| Fundamentos / Ingeniería de Software | IFE-1015 |

## Autores

| Integrante | Rol | Responsabilidades |
|---|---|---|
| **ROSSEMBERT JARED ORTIZ REYES** | A: Arquitectura, ruteo y gestión | Viabilidad, riesgos, Gantt, UML de clases, grafo y Dijkstra, benchmark, refactorización |
| **CELESTE ANYELIQUE GARZA MAURICIO** | B: Datos, despacho y calidad | Requerimientos, casos de uso, cola de prioridad, pila de auditoría, índices, pruebas |

---

## 1. Resumen ejecutivo

Aplicación de escritorio (Windows Forms, C# sobre .NET 10) para administrar envíos de paquetería. Cubre la recepción de pedidos, el despacho priorizado (express antes que estándar), la auditoría con reversión de operaciones, un catálogo indexado por número de guía, el cálculo de rutas óptimas sobre un grafo ponderado y el ordenamiento masivo con pruebas de rendimiento.

Las estructuras de datos y los algoritmos de la lógica del sistema están implementados desde cero, sin `List`, `Stack`, `Queue`, `Dictionary` ni `PriorityQueue`.

La aplicación no usa paquetes de terceros. El proyecto de pruebas usa xUnit y coverlet.

### Requisitos y ejecución

Windows y SDK de .NET 10.

```bash
dotnet build LogisticsSystem.sln
dotnet run --project LogisticsSystem
dotnet test LogisticsSystem.sln
```

## 2. Uso de la aplicación

1. **Recepción:** registre clientes, agregue paquetes y cree el pedido. El buffer (estático o dinámico) solo se puede cambiar cuando está vacío.
2. **Despacho:** despache el siguiente pedido, cancele, marque como entregado o deshaga la última operación.
3. **Catálogo:** busque, elimine o actualice paquetes por guía y alterne entre ABB y tabla hash.
4. **Red y unidades:** agregue nodos, caminos y vehículos.
5. **Rutas:** elija origen y destino para ver el mapa, la hoja de ruta (exportable a `.txt`) y la traza de Dijkstra.
6. **Ordenamiento:** ordene por peso, código postal o urgencia, ejecute el banco de pruebas y exporte a CSV.

## 3. Arquitectura

```mermaid
flowchart TD
    F[Forms: interfaz Windows Forms] --> S[Services: casos de uso y algoritmos]
    S --> M[Models: dominio logístico]
    S --> D[DataStructures: TDAs propios]
    S --> A[Abstractions: interfaces]
    D --> A
    M --> D
```

```
LogisticsSystem.sln
LogisticsSystem/
  Abstractions/     Interfaces de los TDAs
  DataStructures/   Pila, heap, ABB, hash, buffers, arreglo dinámico
  Models/           Package, Order, Customer, Vehicle, nodos y aristas
  Services/         Despacho, ruteo, ordenamiento, benchmarks
  Forms/            Interfaz gráfica
  Data/             demo_data.json
LogisticsSystem.Tests/   Pruebas unitarias y de integración
.github/workflows/ci.yml Compilación y pruebas automáticas
```

---

## 4. Estudio de viabilidad

| Dimensión | Análisis | Dictamen |
|---|---|---|
| Técnica | C# y .NET 10 son gratuitos y maduros. El alcance usa temas del semestre y no requiere servidor ni base de datos. | Viable |
| Operativa | La interfaz sigue el flujo del almacén (recepción, despacho, ruta). Se estima una capacitación corta, de unas 2 horas. | Viable |
| Económica | Sin costo de licencias para uso académico. El costo principal es el tiempo de desarrollo. | Viable |
| Legal | Se manejan nombre, teléfono y dirección de clientes. En producción se debe cumplir la Ley Federal de Protección de Datos Personales en Posesión de los Particulares. Las pruebas deben usar datos ficticios. | Viable con condiciones |

**Limitación:** la información se mantiene en memoria. Para operar en una empresa real se necesitaría persistencia.

### Análisis costo/beneficio (estimado)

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

## 5. Matriz de riesgos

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

## 6. Cronograma (Gantt)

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

## 7. Catálogo de requerimientos

Estructura basada en IEEE 830.

### Funcionales

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-01 | Registrar clientes con nombre, teléfono, dirección y zona (C.P.) | Alta |
| RF-02 | Crear pedidos con uno o más paquetes y generar guías únicas | Alta |
| RF-03 | Recibir pedidos en un buffer estático o dinámico | Media |
| RF-04 | Despachar express antes que estándar | Alta |
| RF-05 | Asignar carga según peso y volumen disponibles (mejor ajuste) | Alta |
| RF-06 | Cancelar pedidos y marcar entregas | Media |
| RF-07 | Registrar operaciones y deshacer la última | Alta |
| RF-08 | Buscar, actualizar y eliminar paquetes por guía | Alta |
| RF-09 | Administrar nodos, caminos y vehículos | Alta |
| RF-10 | Calcular la ruta mínima con Dijkstra y generar la hoja de ruta | Alta |
| RF-11 | Ordenar paquetes por peso, C.P. o urgencia | Alta |
| RF-12 | Ejecutar benchmarks de búsqueda y ordenamiento | Media |

### No funcionales

| ID | Requerimiento | Criterio de verificación |
|---|---|---|
| RNF-01 | Estructuras implementadas desde cero | Revisión de código |
| RNF-02 | Búsqueda en O(1) u O(log n) promedio | Benchmark de búsqueda |
| RNF-03 | Ordenamiento en O(n log n) | Benchmark de ordenamiento |
| RNF-04 | Entradas inválidas informadas sin cerrar la aplicación | Pruebas de validación |
| RNF-05 | Código modular por capas | Revisión de arquitectura |
| RNF-06 | Ejecución en Windows con .NET 10 | Compilación en CI |

## 8. Diagramas UML

### Casos de uso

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

### Especificación de escenarios principales

| Caso | Precondición | Flujo principal | Flujo alterno | Postcondición |
|---|---|---|---|---|
| Crear pedido | Cliente registrado en zona cubierta | Capturar paquetes, validar y confirmar | Datos inválidos o buffer lleno: se rechaza | Pedido en cola y paquetes indexados |
| Despachar | Cola con pedidos | Consultar el prioritario, elegir vehículo y cargar | Sin cupo: el pedido sigue al inicio de la cola | Pedido en tránsito |
| Deshacer | Pila de auditoría con entradas | Leer el tope, revertir y extraer | No reversible: la entrada se conserva | Estado anterior restaurado |
| Calcular ruta | Red con nodos | Elegir origen y destino y ejecutar Dijkstra | Destino inalcanzable: se avisa | Ruta y hoja de ruta visibles |

### Diagrama de clases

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

## 9. Plan de pruebas

La suite en `LogisticsSystem.Tests/` contiene 226 métodos de prueba (`Fact`/`Theory`), unitarios y de integración, que generan 311 casos. Resultado reportado en configuración Release (.NET SDK 10.0.402, Windows x64): **311 aprobadas, 0 fallidas**.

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

---

## 10. Estructuras de datos y complejidad

| Estructura / algoritmo | Justificación | Tiempo | Espacio |
|---|---|---|---|
| Buffer circular estático / dinámico | Recepción FIFO sin desplazar elementos | Insertar y extraer O(1) (amortizado al crecer) | O(capacidad) |
| Montículo binario | Siempre expone el pedido prioritario | Insertar/extraer O(log n); consultar O(1) | O(n) |
| Pila enlazada | Deshacer en orden LIFO | Push/Pop O(1) | O(n) |
| Árbol binario de búsqueda | Índice ordenado por guía | Promedio O(log n); peor O(n) | O(n) |
| Tabla hash (encadenamiento) | Acceso directo por guía; rehash con factor > 0.75 | Promedio O(1); peor O(n) | O(n + m) |
| Grafo con listas de adyacencia | La red de calles tiene pocas aristas | Recorrer vecinos O(grado) | O(V + E) |
| Dijkstra con heap propio | Distancias positivas | O((V + E) log V) | O(V + E) |
| QuickSort | Rápido en memoria; usa inserción en particiones de 16 elementos o menos | Promedio O(n log n); peor O(n²) | Pila O(log n) |
| MergeSort | Referencia estable | O(n log n) | O(n) |
| HeapSort | Garantía en el peor caso | O(n log n) | O(1) |

## 11. Trazas de algoritmos

### Dijkstra: de N01 a N05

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

### Árbol binario de búsqueda (ejemplo ilustrativo)

Al insertar las claves 50, 30, 70, 20 y 40:

```mermaid
flowchart TD
    A((50)) --> B((30))
    A --> C((70))
    B --> D((20))
    B --> E((40))
```

Buscar 40: `40 < 50` (izquierda), `40 > 30` (derecha), `40 = 40` (encontrado). Se visitan 3 nodos.

### Tabla hash

Función tipo djb2: `h = 5381`; por cada carácter, `h = (h × 33) XOR c`; cubeta = `h mod m`. Con enteros de 32 bits, la guía `MX1234567890` y `m = 101` dan la cubeta **56**. Las colisiones se agregan a la lista de esa cubeta.

## 12. Benchmarks

> Tiempos medidos en Windows x64 (NT 10.0.26300.0), runtime .NET 10.0.13, 16 procesadores lógicos y 15.2 GB de memoria disponible para el runtime. Cambian según el equipo.

### Ordenamiento por peso (semilla 2026, mediana de 5 repeticiones)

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

### Búsqueda (5,000 consultas)

| N | Secuencial µs | ABB µs | Hash µs | Comparaciones Sec. / ABB / Hash |
|---|---|---|---|---|
| 10,000 | 26.922 | 0.144 | 0.024 | 4,924 / 15.8 / 1.37 |
| 50,000 | 132.192 | 0.231 | 0.026 | 25,243 / 19.5 / 1.23 |
| 100,000 | 282.241 | 0.365 | 0.036 | 50,558 / 20.3 / 1.22 |

La búsqueda secuencial crece de forma lineal, el ABB de forma logarítmica y la tabla hash se mantiene en poco más de una comparación.

---

## 13. Conclusiones

El proyecto integra Estructura de Datos e Ingeniería de Software en un problema de logística. Las mediciones muestran que elegir bien la estructura reduce de forma importante el costo de búsqueda, y la separación por capas

