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
| **ROSSEMBERT JARED ORTIZ REYES** | Arquitectura, algoritmos de ruteo y gestión | Viabilidad, riesgos, cronograma, UML de clases, grafo y Dijkstra, benchmark y refactorización |

## Descripción

Aplicación de escritorio para administrar envíos de paquetería: recepción de pedidos, despacho priorizado, inventario y catálogo por número de guía, auditoría con reversión de operaciones, cálculo de rutas óptimas y pruebas comparativas de rendimiento.

Las estructuras de datos de la lógica del sistema (pila, montículo, árbol binario de búsqueda, tabla hash, buffers y grafo) están implementadas desde cero.

---

## 1. Requerimientos

### Requerimientos del sistema

| Elemento | Requisito |
|---|---|
| Sistema operativo | Windows (la interfaz usa Windows Forms) |
| SDK | .NET 10 |
| IDE (opcional) | Visual Studio 2026 con la carga de trabajo «Desarrollo de escritorio de .NET», o cualquier editor con la CLI de .NET |
| Control de versiones | Git (para clonar el repositorio) |

La aplicación no usa paquetes de terceros. Las pruebas usan xUnit y coverlet, que se descargan de NuGet al restaurar (requiere internet la primera vez).

### Requerimientos funcionales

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

### Requerimientos no funcionales

| ID | Requerimiento |
|---|---|
| RNF-01 | Estructuras de datos implementadas desde cero |
| RNF-02 | Búsqueda indexada en O(1) u O(log n) en promedio |
| RNF-03 | Ordenamiento en O(n log n) en promedio |
| RNF-04 | Entradas inválidas informadas sin cerrar la aplicación |
| RNF-05 | Código modular organizado por capas |

---

## 2. Arquitectura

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

### Estructuras y algoritmos principales

| Componente | Uso en el sistema | Complejidad temporal |
|---|---|---|
| Montículo binario | Cola de prioridad de despacho | Insertar y extraer O(log n) |
| Pila enlazada | Historial para deshacer | O(1) |
| Tabla hash | Índice por número de guía | Promedio O(1), peor O(n) |
| Árbol binario de búsqueda | Índice alternativo por guía | Promedio O(log n), peor O(n) |
| Buffer circular | Recepción de pedidos | O(1) (amortizado si crece) |
| Grafo con listas de adyacencia | Red de distribución | Espacio O(V + E) |
| Dijkstra | Ruta más corta | O((V + E) log V) |
| QuickSort | Ordenamiento de paquetes | Promedio O(n log n), peor O(n²) |
| MergeSort y HeapSort | Comparación de rendimiento | O(n log n) |

### Principios de diseño (POO)

- **Abstracción:** los TDAs se definen mediante interfaces como `IStack<T>`, `IPriorityQueue<T>` e `IIndex<T>`.
- **Encapsulamiento:** los nodos y arreglos internos de las estructuras son privados.
- **Polimorfismo:** el catálogo puede usar un ABB o una tabla hash a través de la misma interfaz.
- **Responsabilidad única:** la interfaz, la lógica, el dominio y las estructuras están en capas separadas.
- **Excepciones:** las operaciones sobre estructuras vacías lanzan una excepción controlada.

### Gestión de memoria

C# administra la memoria con un recolector de basura, por lo que no se libera manualmente. Las estructuras propias ayudan soltando las referencias que ya no usan: `Pop` desvincula el nodo y su dato, y `Dequeue` limpia la casilla del montículo. Los arreglos crecen cuando se llenan (por ejemplo, el montículo duplica su capacidad).

---

## 3. Compilación y ejecución

### Obtener el código

Clone el repositorio con `git clone` o descargue el ZIP desde GitHub y descomprímalo. Después abra una terminal en la carpeta que contiene `LogisticsSystem.sln`.

### Desde la terminal

```bash
dotnet --version                              # debe mostrar 10.x
dotnet restore LogisticsSystem.sln
dotnet build LogisticsSystem.sln
dotnet run --project LogisticsSystem
```

### Desde Visual Studio

1. Abra `LogisticsSystem.sln`.
2. Establezca `LogisticsSystem` como proyecto de inicio.
3. Presione **F5** para ejecutar.

> Al compilar en Windows, el proyecto cierra automáticamente cualquier instancia abierta de `LogisticsSystem.exe`. Los datos que no se hayan exportado se pierden.

### Ejecutar las pruebas

```bash
dotnet test LogisticsSystem.sln
```

---

## 4. Uso básico

La aplicación inicia **vacía**. Para cargar los datos de ejemplo, pulse **«Cargar datos JSON»** y seleccione `demo_data.json`.

| Pestaña | Qué se puede hacer |
|---|---|
| Recepción y Pedidos | Registrar clientes, agregar paquetes, crear pedidos y liberarlos a despacho |
| Despacho y Flota | Despachar el siguiente pedido, cancelar o deshacer la última acción |
| Rutas y Mapa | Calcular rutas, bloquear tramos, completar entregas y guardar la hoja de ruta |
| Inventario y Catálogo | Filtrar, ordenar, buscar, mover o eliminar paquetes y elegir ABB o hash |
| Red y Unidades | Agregar vehículos, caminos y nodos |
| Análisis de Rendimiento | Comparar búsqueda y ordenamiento con 10,000, 50,000 y 100,000 elementos |

### Bloqueo de tramos

En **Rutas y Mapa** se selecciona un camino y se pulsa **«Bloquear tramo»** para simular un cierre vial.

- Dijkstra ignora los tramos bloqueados y la ruta activa se recalcula automáticamente.
- Si todos los accesos a un destino están cerrados, no se encuentra ruta.
- El mismo botón cambia a **«Desbloquear tramo»**, y **«Reabrir todas»** libera todos los caminos.

**Cómo funciona:** cada camino (`RoadEdge`) tiene la propiedad `IsBlocked`. Al bloquear un tramo se marca (en ambos sentidos si es de doble vía) y Dijkstra lo omite al revisar los vecinos. El camino no se elimina del grafo, por eso se puede reabrir.

Ejemplo: la ruta de N01 a N04 mide 12.7 km. Al bloquear el tramo N02–N04, cambia al camino directo de 14 km.

### Filtros del inventario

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

La información se mantiene en memoria: al cerrar la aplicación se pierden los cambios.

---

## 5. Estudio de viabilidad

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

---

## 6. Matriz de riesgos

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

## 7. Cronograma (Gantt)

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

## 8. Casos de uso y diagrama de clases (UML)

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

---

## 9. Plan de pruebas

La suite en `LogisticsSystem.Tests/` contiene pruebas unitarias y de integración (229 atributos `Fact`/`Theory`). Se ejecuta con `dotnet test LogisticsSystem.sln`.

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

## 10. Estructuras de datos y análisis de complejidad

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

---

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

---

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

El proyecto integra Estructura de Datos e Ingeniería de Software en un problema de logística. Las mediciones muestran que elegir bien la estructura reduce de forma importante el costo de búsqueda, y la separación por capas facilita probar y mantener cada parte del sistema por separado.

Como trabajo a futuro se propone agregar persistencia de datos y evaluar un árbol balanceado (AVL) para el índice ordenado.








