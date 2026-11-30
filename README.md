# Logistics Management and Dynamic Routing System

Integrative project (Data Structures + Software Engineering) - Tecnologico Nacional de Mexico, Computer Engineering, 3rd semester.

Windows Forms application written in C# on **.NET 10**. This repository contains **Phases 2, 3 and 4**:

| Phase | Content | Main files |
|-------|---------|-----------|
| 2 | Architecture, abstract interfaces, TDAs of nodes/edges/fleet, packages/customers/orders, static and dynamic reception buffers | `Abstractions/`, `Models/`, `DataStructures/CircularBuffer.cs`, `StaticBuffer.cs`, `DynamicBuffer.cs`, `DistributionNetwork.cs` |
| 3 | Priority queue (binary heap), audit stack with undo, integration with vehicle load assignment | `BinaryHeapPriorityQueue.cs`, `LinkedStack.cs`, `AuditLog.cs`, `DispatchService.cs` |
| 4 | Package index (BST and hash table with chaining), sequential baseline and benchmark | `BinarySearchTree.cs`, `ChainedHashTable.cs`, `SequentialIndex.cs`, `PackageCatalog.cs`, `SearchBenchmark.cs` |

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
4. **Network tab**: add nodes, roads and vehicles. Dijkstra comes in Phase 5.

All data is fictitious (Ley Federal de Proteccion de Datos Personales).

## Licenses
.NET and Visual Studio Community: free for academic use. No third-party packages.
