# Logistics Management and Dynamic Routing System

Integrative project (Data Structures + Software Engineering) - Tecnologico Nacional de Mexico, Computer Engineering, 3rd semester.

Windows Forms application written in C# on **.NET 10**. This repository contains **Phases 2, 3, 4 and 5**:

| Phase | Content | Main files |
|-------|---------|-----------|
| 2 | Architecture, abstract interfaces, TDAs of nodes/edges/fleet, packages/customers/orders, static and dynamic reception buffers | `Abstractions/`, `Models/`, `DataStructures/CircularBuffer.cs`, `StaticBuffer.cs`, `DynamicBuffer.cs`, `DistributionNetwork.cs` |
| 3 | Priority queue (binary heap), audit stack with undo, integration with vehicle load assignment | `BinaryHeapPriorityQueue.cs`, `LinkedStack.cs`, `AuditLog.cs`, `DispatchService.cs` |
| 4 | Package index (BST and hash table with chaining), sequential baseline and benchmark | `BinarySearchTree.cs`, `ChainedHashTable.cs`, `SequentialIndex.cs`, `PackageCatalog.cs`, `SearchBenchmark.cs` |
| 5 | Weighted graph routing: Dijkstra with our own binary heap, recursive reconstruction of the minimum path, driver's route sheet, step-by-step trace and network map | `IRouteFinder.cs`, `DijkstraRouter.cs`, `PathReconstructor.cs`, `RouteSheetBuilder.cs`, `RouteResult.cs`, `DijkstraStep.cs`, `RouteLeg.cs`, `NetworkMapPanel.cs`, `MainForm.Routes.cs` |

## Requirements
- Windows 10/11
- Visual Studio 2026 with the ".NET desktop development" workload and the .NET 10 SDK

## Build and run
1. Open `LogisticsSystem.sln`.
2. Press **F5** (or `dotnet run --project LogisticsSystem` from a terminal).

## Architecture (layers)
`Forms` (UI) -> `Services` (use cases) -> `Models` (domain) -> `DataStructures` / `Abstractions` (TDAs written from scratch).

No native collections (`List`, `Stack`, `Queue`, `Dictionary`, `PriorityQueue`) are used in the data structures or services; only arrays and our own classes. The UI uses WinForms controls only to display data.

## Using the application
1. **Reception tab**: register customers, add packages to a draft, create the order. Choose a static or dynamic buffer (it must be empty to change it).
2. **Dispatch tab**: release the buffer, dispatch the next order (express first, then FIFO), cancel, mark as delivered and undo the last operation.
3. **Catalog tab**: search / delete / update packages by guide, switch between BST and hash table, generate demo data and run the benchmark (10,000, 50,000 and 100,000 elements).
4. **Network tab**: add nodes, roads and vehicles.
5. **Routes tab**: pick an origin and a destination (and optionally a vehicle) and press *Calcular ruta óptima*. You get the network map with the optimal route in red, the driver's route sheet (can be saved as `.txt`), the step-by-step Dijkstra trace and the table of minimum distances from the origin. If the destination is unreachable (disconnected network) the application says so instead of failing. Tip: add a node without roads in the Network tab to see that case.

All data is fictitious (Ley Federal de Proteccion de Datos Personales).

## Licenses
.NET and Visual Studio Community: free for academic use. No third-party packages.
