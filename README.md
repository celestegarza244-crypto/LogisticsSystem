# Logistics Management and Dynamic Routing System

Integrative project (Data Structures + Software Engineering) - Tecnologico Nacional de Mexico, Computer Engineering, 3rd semester.

Windows Forms application written in C# on **.NET 10**. This repository contains **Phases 2, 3, 4, 5, 6 and 7**:

| Phase | Content | Main files |
|-------|---------|-----------|
| 2 | Architecture, abstract interfaces, TDAs of nodes/edges/fleet, packages/customers/orders, static and dynamic reception buffers | `Abstractions/`, `Models/`, `DataStructures/CircularBuffer.cs`, `StaticBuffer.cs`, `DynamicBuffer.cs`, `DistributionNetwork.cs` |
| 3 | Priority queue (binary heap), audit stack with undo, integration with vehicle load assignment | `BinaryHeapPriorityQueue.cs`, `LinkedStack.cs`, `AuditLog.cs`, `DispatchService.cs` |
| 4 | Package index (BST and hash table with chaining), sequential baseline and benchmark | `BinarySearchTree.cs`, `ChainedHashTable.cs`, `SequentialIndex.cs`, `PackageCatalog.cs`, `SearchBenchmark.cs` |
| 5 | Weighted graph routing: Dijkstra with our own binary heap, recursive reconstruction of the minimum path, driver's route sheet, step-by-step trace and network map | `IRouteFinder.cs`, `DijkstraRouter.cs`, `PathReconstructor.cs`, `RouteSheetBuilder.cs`, `RouteResult.cs`, `DijkstraStep.cs`, `RouteLeg.cs`, `NetworkMapPanel.cs`, `MainForm.Routes.cs` |
| 6 | Mass sorting: QuickSort (median of three, recursion on the smaller part, insertion sort for small partitions), MergeSort and InsertionSort as references, package comparers by weight / ZIP code / urgency, automated benchmark with 10,000, 50,000 and 100,000 packages and log-log chart | `ISortAlgorithm.cs`, `QuickSorter.cs`, `MergeSorter.cs`, `InsertionSorter.cs`, `PackageComparers.cs`, `CountingComparer.cs`, `SortSupport.cs`, `SortBenchmark.cs`, `SortBenchmarkChart.cs`, `MainForm.Sorting.cs` |

| 7 | Tests, refactoring and closing: xUnit project with unit and integration tests (edge cases: empty stack/queue, full buffer, disconnected graph, invalid weights, cyclic predecessors), SOLID refactoring (dependency injection of the priority queue, `Revert` split by responsibility), input hardening (NaN / infinity), iterative fallback for very long routes, CI workflow | `LogisticsSystem.Tests/`, `.github/workflows/ci.yml`, `DispatchService.cs`, `PathReconstructor.cs`, `DistributionNode.cs`, `PackageDraft.cs`, `Vehicle.cs` |

## Requirements
- Windows 10/11
- Visual Studio 2026 with the ".NET desktop development" workload and the .NET 10 SDK

## Run the tests (Phase 7)
```
dotnet test LogisticsSystem.sln
```
or *Test > Run All Tests* in Visual Studio. The `LogisticsSystem.Tests` project uses xUnit (a development-only dependency; the application itself still has no third-party packages). Code coverage: `dotnet test --collect:"XPlat Code Coverage"`. The same command runs on every push through GitHub Actions (`.github/workflows/ci.yml`).

## Build and run
1. Open `LogisticsSystem.sln`.
2. Press **F5** (or `dotnet run --project LogisticsSystem` from a terminal).

## Architecture (layers)
`Forms` (UI) -> `Services` (use cases) -> `Models` (domain) -> `DataStructures` / `Abstractions` (TDAs written from scratch).

No native collections (`List`, `Stack`, `Queue`, `Dictionary`, `PriorityQueue`) are used in the data structures or services; only arrays and our own classes. The UI uses WinForms controls only to display data.

## Repository layout
```
LogisticsSystem.sln
LogisticsSystem/            application (Forms, Services, Models, DataStructures, Abstractions)
LogisticsSystem.Tests/      xUnit tests (DataStructures, Models, Services, Integration, Support)
.github/workflows/ci.yml    build + tests on every push
```

## The simulation: a generic parcel company
The application simulates a generic parcel company (packages have no specific content: only weight, size, destination and service level). Every phase works on the same data and the **ZIP code (C.P.) is the key that links them**:

| Piece | How it is related |
|-------|-------------------|
| Network (phase 2/5) | Every node has a C.P. The *delivery* nodes are the **service zones** the company covers; the central warehouse is where every route starts. |
| Customers | A customer lives in one zone (chosen from the covered zones). |
| Packages / orders | The destination C.P. of a package must belong to a delivery node: the warehouse rejects orders to zones without service. Choosing a customer proposes its C.P. |
| Package location (phase 4) | Follows the state of the order automatically: *Recepción* -> *Andén de despacho* -> *En tránsito (placa)* -> *Entregado* / *Cancelado* (and back when an operation is undone). |
| Dispatch (phase 3) | Express first, then FIFO; the order goes to the best-fit vehicle. Tables show the destination zone(s) of each order. |
| Routes (phase 5) | **Ruta de reparto del vehículo**: from the central warehouse the vehicle visits the zones of the orders it really carries (nearest zone first, every leg is a Dijkstra shortest path) and returns. The driver's sheet lists, per stop, the orders and tracking numbers to hand over. |
| Catalog and sorting (phase 4/6) | Demo packages are warehouse stock destined to the real zones with realistic size/weight and an aisle per zone, so sorting by C.P. groups the packages by delivery zone. |

On start-up the program loads 3 customers, 3 vehicles, the 6-node network and **6 sample orders waiting in the priority queue**. Suggested tour: tab 2 *Despachar siguiente* a few times -> tab 5 choose a vehicle and press *Ruta de reparto del vehículo* -> tab 3 search a guide and see its location -> tab 2 *Marcar como entregado*.

## Using the application
1. **Reception tab**: register customers (with their zone), add packages to a draft (C.P. must be a covered zone), create the order. Choose a static or dynamic buffer (it must be empty to change it).
2. **Dispatch tab**: release the buffer, dispatch the next order (express first, then FIFO), cancel, mark as delivered and undo the last operation.
3. **Catalog tab**: search / delete / update packages by guide, switch between BST and hash table, generate warehouse stock and run the benchmark (10,000, 50,000 and 100,000 elements).
4. **Network tab**: add nodes (a delivery node needs its C.P. and becomes a new service zone), roads and vehicles.
5. **Routes tab**: *Ruta punto a punto*: pick an origin and a destination (and optionally a vehicle) to get the network map with the optimal route in red, the driver's route sheet (can be saved as `.txt`), the step-by-step Dijkstra trace and the table of minimum distances. *Ruta de reparto del vehículo*: pick a vehicle that has dispatched orders on board to get its whole delivery route. If a destination is unreachable (disconnected network) the application says so instead of failing. Tip: add a delivery node without roads in the Network tab to see that case.
6. **Sorting tab**: choose a criterion (weight, ZIP code or urgency) and an algorithm and press *Ordenar catálogo* to sort the packages of the catalog; the time and the number of comparisons are shown. *Ejecutar prueba* runs QuickSort, MergeSort and InsertionSort with 10,000, 50,000 and 100,000 packages (median of several repetitions), draws the log-log chart against the theoretical curves and can export the results to CSV. Run it in **Release** mode for reliable times.

All data is fictitious (Ley Federal de Proteccion de Datos Personales).

## Licenses
.NET and Visual Studio Community: free for academic use. No third-party packages.
