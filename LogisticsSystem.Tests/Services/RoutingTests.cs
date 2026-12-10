using LogisticsSystem.Tests.Support;

namespace LogisticsSystem.Tests.Services;

/// <summary>Grafo ponderado con listas de adyacencia (RF-13).</summary>
public class DistributionNetworkTests
{
    [Fact]
    public void AddNode_AssignsConsecutiveIndexesAndCodes()
    {
        DistributionNetwork network = new();

        DistributionNode first = network.AddNode("  Almacén  ", NodeType.CentralWarehouse);
        DistributionNode second = network.AddNode("Acopio", NodeType.CollectionCenter);

        Assert.Equal(0, first.Index);
        Assert.Equal("N02", second.Code);
        Assert.Equal("Almacén", first.Name);
        Assert.Equal(2, network.NodeCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void AddNode_RejectsBlankNames(string? name)
    {
        DistributionNetwork network = new();

        Assert.Throws<ArgumentException>(() => network.AddNode(name!, NodeType.DeliveryAddress));
        Assert.Equal(0, network.NodeCount);
    }

    [Fact]
    public void AddRoad_TwoWay_CreatesTwoDirectedEdges()
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Equal(2, network.EdgeCount);
        Assert.True(network.GetNode(0).HasEdgeTo(network.GetNode(1)));
        Assert.True(network.GetNode(1).HasEdgeTo(network.GetNode(0)));
    }

    [Fact]
    public void AddRoad_OneWay_CreatesOneDirectedEdge()
    {
        DistributionNetwork network = new();
        network.AddNode("A", NodeType.CollectionCenter);
        network.AddNode("B", NodeType.CollectionCenter);

        network.AddRoad(0, 1, 4, false);

        Assert.Equal(1, network.EdgeCount);
        Assert.True(network.GetNode(0).HasEdgeTo(network.GetNode(1)));
        Assert.False(network.GetNode(1).HasEdgeTo(network.GetNode(0)));
    }

    [Fact]
    public void AddRoad_Duplicate_IsRejected_AndNothingChanges()
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Throws<InvalidOperationException>(() => network.AddRoad(0, 1, 9, true));
        Assert.Throws<InvalidOperationException>(() => network.AddRoad(1, 0, 9, false));

        Assert.Equal(2, network.EdgeCount);
    }

    [Fact]
    public void AddRoad_TwoWayWhenOneDirectionExists_DoesNotLeaveItHalfDone()
    {
        DistributionNetwork network = new();
        network.AddNode("A", NodeType.CollectionCenter);
        network.AddNode("B", NodeType.CollectionCenter);
        network.AddRoad(1, 0, 3, false);   // B -> A already exists

        Assert.Throws<InvalidOperationException>(() => network.AddRoad(0, 1, 3, true));

        Assert.Equal(1, network.EdgeCount);
        Assert.False(network.GetNode(0).HasEdgeTo(network.GetNode(1)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void AddRoad_InvalidWeight_IsRejected_AndNothingChanges(double km)
    {
        DistributionNetwork network = new();
        network.AddNode("A", NodeType.CollectionCenter);
        network.AddNode("B", NodeType.CollectionCenter);

        Assert.Throws<ArgumentException>(() => network.AddRoad(0, 1, km, true));

        Assert.Equal(0, network.EdgeCount);
        Assert.Equal(0, network.GetNode(0).EdgeCount);
        Assert.Equal(0, network.GetNode(1).EdgeCount);
    }

    [Fact]
    public void AddRoad_ToItself_IsRejected()
    {
        DistributionNetwork network = TestNetworks.Line(1);

        Assert.Throws<ArgumentException>(() => network.AddRoad(0, 0, 5, true));
    }

    [Fact]
    public void AddRoad_WithAnUnknownNode_ThrowsOutOfRange()
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => network.AddRoad(0, 5, 3, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => network.AddRoad(-1, 1, 3, true));
        Assert.Equal(2, network.EdgeCount);
    }

    [Fact]
    public void GetNode_OutOfRange_Throws()
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => network.GetNode(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => network.GetNode(-1));
    }

    [Fact]
    public void DemoData_BuildsTheNetworkOfSection5()
    {
        DistributionNetwork network = new();
        PackageCatalog catalog = new();
        WarehouseService warehouse = new(catalog);
        VehicleFleet fleet = new();

        DemoData.Seed(warehouse, fleet, network);

        Assert.Equal(6, network.NodeCount);
        Assert.Equal(16, network.EdgeCount);   // 8 two-way roads
        Assert.Equal(3, fleet.Count);
        Assert.Equal(3, warehouse.GetCustomers().Length);
    }
}

/// <summary>Dijkstra con heap propio (RF-14, RF-16): casos CP-R01 a CP-R07 y CP-R10 de la Sección 5.</summary>
public class DijkstraRouterTests
{
    [Fact]
    public void CPR01_NormalRoute_N01ToN05()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        RouteResult route = router.FindShortestPath(0, 4);

        Assert.True(route.Found);
        Assert.Equal(15.3, route.TotalKm, 9);
        Assert.Equal(new[] { "N01", "N02", "N05" }, route.Path.Select(n => n.Code).ToArray());
    }

    [Fact]
    public void CPR02_ShortcutThatIsNotOptimal_IsDiscarded()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        RouteResult route = router.FindShortestPath(0, 3);

        Assert.Equal(12.7, route.TotalKm, 9);   // not the 14 km direct road
        Assert.Equal(new[] { "N01", "N02", "N04" }, route.Path.Select(n => n.Code).ToArray());
    }

    [Fact]
    public void CPR03_LongestRoute_N01ToN06()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        RouteResult route = router.FindShortestPath(0, 5);

        Assert.Equal(26.5, route.TotalKm, 9);
        Assert.Equal(new[] { "N01", "N03", "N06" }, route.Path.Select(n => n.Code).ToArray());
    }

    [Fact]
    public void CPR04_OriginEqualsDestination_IsAZeroKmRouteOfOneNode()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        RouteResult route = router.FindShortestPath(0, 0);

        Assert.True(route.Found);
        Assert.Equal(0, route.TotalKm);
        Assert.Single(route.Path);
        Assert.Empty(RouteSheetBuilder.BuildLegs(route));
    }

    [Fact]
    public void CPR05_IsolatedNode_ReportsNoRouteWithoutThrowing()
    {
        DistributionNetwork network = TestNetworks.Demo();
        DistributionNode isolated = network.AddNode("Nodo aislado", NodeType.DeliveryAddress);
        DijkstraRouter router = new(network);

        RouteResult route = router.FindShortestPath(0, isolated.Index);

        Assert.False(route.Found);
        Assert.Empty(route.Path);
        Assert.True(double.IsPositiveInfinity(route.TotalKm));
    }

    [Fact]
    public void CPR05b_Disconnected_RouteFromTheIsolatedNode_AlsoFails()
    {
        DistributionNetwork network = TestNetworks.Demo();
        DistributionNode isolated = network.AddNode("Nodo aislado", NodeType.DeliveryAddress);
        DijkstraRouter router = new(network);

        RouteResult route = router.FindShortestPath(isolated.Index, 0);

        Assert.False(route.Found);
        Assert.Equal(0, route.DistanceTo(isolated.Index));
    }

    [Fact]
    public void CPR06_OneWayRoad_IsOnlyUsableInItsDirection()
    {
        DistributionNetwork network = new();
        network.AddNode("A", NodeType.CentralWarehouse);
        network.AddNode("B", NodeType.DeliveryAddress);
        network.AddRoad(0, 1, 7, false);   // A -> B only
        DijkstraRouter router = new(network);

        RouteResult forward = router.FindShortestPath(0, 1);
        RouteResult backward = router.FindShortestPath(1, 0);

        Assert.True(forward.Found);
        Assert.Equal(7, forward.TotalKm);
        Assert.False(backward.Found);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(6, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 6)]
    public void CPR07_InvalidIndex_ThrowsArgumentOutOfRange(int origin, int destination)
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        Assert.Throws<ArgumentOutOfRangeException>(() => router.FindShortestPath(origin, destination));
    }

    [Fact]
    public void EmptyNetwork_AnyIndexIsInvalid()
    {
        DijkstraRouter router = new(new DistributionNetwork());

        Assert.Throws<ArgumentOutOfRangeException>(() => router.FindShortestPath(0, 0));
    }

    [Fact]
    public void Constructor_RejectsNullNetwork()
    {
        Assert.Throws<ArgumentNullException>(() => new DijkstraRouter(null!));
    }

    [Fact]
    public void CPR10_AddingARoad_ChangesTheNextRoute()
    {
        DistributionNetwork network = new();
        network.AddNode("A", NodeType.CentralWarehouse);
        network.AddNode("B", NodeType.CollectionCenter);
        network.AddNode("C", NodeType.DeliveryAddress);
        network.AddRoad(0, 1, 10, true);
        network.AddRoad(1, 2, 10, true);
        DijkstraRouter router = new(network);   // the same router instance is reused

        RouteResult before = router.FindShortestPath(0, 2);
        network.AddRoad(0, 2, 5, true);
        RouteResult after = router.FindShortestPath(0, 2);

        Assert.Equal(20, before.TotalKm);
        Assert.Equal(3, before.Path.Length);
        Assert.Equal(5, after.TotalKm);
        Assert.Equal(2, after.Path.Length);
    }

    [Fact]
    public void Distances_AndPredecessors_MatchTheDesktopTestOfSection5()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        RouteResult route = router.FindShortestPath(0, 5);

        double[] expectedKm = { 0, 8.5, 21, 12.7, 15.3, 26.5 };
        int[] expectedPrevious = { -1, 0, 0, 1, 1, 2 };
        for (int i = 0; i < 6; i++)
        {
            Assert.Equal(expectedKm[i], route.DistanceTo(i), 9);
            Assert.Equal(expectedPrevious[i], route.PreviousOf(i));
        }
    }

    [Fact]
    public void Trace_ReproducesTheTableOfSection5()
    {
        using CultureScope culture = new();
        DijkstraRouter router = new(TestNetworks.Demo());

        RouteResult route = router.FindShortestPath(0, 4);

        DijkstraStep[] steps = route.Trace;
        Assert.Equal(6, steps.Length);
        Assert.Equal(new[] { "N01", "N02", "N04", "N05", "N03", "N06" }, steps.Select(s => s.Settled.Code).ToArray());
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, steps.Select(s => s.Number).ToArray());

        // Step 1: three roads leave N01 and all of them improve the infinite distance.
        Assert.Equal(3, steps[0].Relaxations.Length);
        Assert.All(steps[0].Relaxations, r => Assert.True(r.Improved && double.IsPositiveInfinity(r.PreviousKm)));
        Assert.Equal("N02(8.5), N04(14), N03(21)", steps[0].QueueSnapshot);

        // Step 2: N04 improves from 14 to 12.7 going through N02.
        Relaxation toN04 = steps[1].Relaxations.Single(r => r.Target.Code == "N04");
        Assert.True(toN04.Improved);
        Assert.Equal(14, toN04.PreviousKm, 9);
        Assert.Equal(12.7, toN04.CandidateKm, 9);
        Assert.Equal("N04(12.7), N05(15.3), N03(21)", steps[1].QueueSnapshot);

        // Step 3: going to N05 through N04 (15.8) is worse than 15.3.
        Relaxation toN05 = steps[2].Relaxations.Single();
        Assert.False(toN05.Improved);
        Assert.Equal(15.8, toN05.CandidateKm, 9);

        // The last step has nothing left to relax and the queue is empty.
        Assert.Empty(steps[5].Relaxations);
        Assert.Equal("(vacía)", steps[5].QueueSnapshot);
    }

    [Fact]
    public void RecordTraceFalse_StillFindsTheRoute_WithoutTrace()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        RouteResult route = router.FindShortestPath(0, 4, recordTrace: false);

        Assert.True(route.Found);
        Assert.Empty(route.Trace);
        Assert.Equal(15.3, route.TotalKm, 9);
    }

    [Fact]
    public void TieBreaking_IsDeterministic()
    {
        // Two equally short routes: the result must always be the same.
        DistributionNetwork network = new();
        for (int i = 0; i < 4; i++)
        {
            network.AddNode("N" + i, NodeType.CollectionCenter);
        }

        network.AddRoad(0, 1, 5, true);
        network.AddRoad(0, 2, 5, true);
        network.AddRoad(1, 3, 5, true);
        network.AddRoad(2, 3, 5, true);
        DijkstraRouter router = new(network);

        string first = string.Join(">", router.FindShortestPath(0, 3).Path.Select(n => n.Code));
        string second = string.Join(">", router.FindShortestPath(0, 3).Path.Select(n => n.Code));

        Assert.Equal(first, second);
        Assert.Equal(10, router.FindShortestPath(0, 3).TotalKm);
    }

    [Theory]
    [InlineData(11)]
    [InlineData(23)]
    [InlineData(57)]
    public void RandomDirectedNetworks_AgreeWithFloydWarshall_ForEveryPair(int seed)
    {
        DistributionNetwork network = TestNetworks.Random(nodeCount: 40, roadAttempts: 130, seed: seed);
        double[,] expected = ReferenceShortestPaths.AllPairs(network);
        DijkstraRouter router = new(network);

        for (int from = 0; from < network.NodeCount; from++)
        {
            for (int to = 0; to < network.NodeCount; to++)
            {
                RouteResult route = router.FindShortestPath(from, to, recordTrace: false);

                if (double.IsPositiveInfinity(expected[from, to]))
                {
                    Assert.False(route.Found);
                }
                else
                {
                    Assert.True(route.Found);
                    Assert.Equal(expected[from, to], route.TotalKm, 9);
                    Assert.Equal(expected[from, to], PathLength(route), 9);
                }
            }
        }
    }

    [Fact]
    public void LongChain_OfThousandsOfNodes_IsRoutedWithoutStackProblems()
    {
        DistributionNetwork network = TestNetworks.Line(3000);
        DijkstraRouter router = new(network);

        RouteResult route = router.FindShortestPath(0, 2999, recordTrace: false);

        Assert.True(route.Found);
        Assert.Equal(2999, route.TotalKm);
        Assert.Equal(3000, route.Path.Length);
        Assert.Equal("N01", route.Path[0].Code);
        Assert.Equal(2999, route.Path[^1].Index);
    }

    /// <summary>Adds up the weight of each road of the returned path, checking that every road exists.</summary>
    private static double PathLength(RouteResult route)
    {
        double total = 0;
        for (int i = 0; i + 1 < route.Path.Length; i++)
        {
            RoadEdge? found = route.Path[i].GetEdges().FirstOrDefault(e => ReferenceEquals(e.Target, route.Path[i + 1]));
            Assert.NotNull(found);
            total += found!.DistanceKm;
        }

        return total;
    }
}

/// <summary>Reconstrucción recursiva del camino mínimo (RF-15).</summary>
public class PathReconstructorTests
{
    [Fact]
    public void Reconstruct_FollowsThePredecessorsFromOriginToDestination()
    {
        DistributionNetwork network = TestNetworks.Demo();
        int[] previous = { -1, 0, 0, 1, 1, 2 };   // Section 5 table

        DistributionNode[] path = PathReconstructor.Reconstruct(network, previous, 4);

        Assert.Equal(new[] { "N01", "N02", "N05" }, path.Select(n => n.Code).ToArray());
    }

    [Fact]
    public void Reconstruct_OfTheOrigin_ReturnsASingleNode()
    {
        DistributionNetwork network = TestNetworks.Demo();

        DistributionNode[] path = PathReconstructor.Reconstruct(network, new[] { -1, 0, 0, 1, 1, 2 }, 0);

        Assert.Single(path);
        Assert.Equal("N01", path[0].Code);
    }

    [Fact]
    public void CPR09_CycleInThePredecessors_ThrowsInsteadOfOverflowingTheStack()
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Throws<InvalidOperationException>(() => PathReconstructor.Reconstruct(network, new[] { 1, 0 }, 0));
    }

    [Fact]
    public void SelfPointingPredecessor_IsACycle()
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Throws<InvalidOperationException>(() => PathReconstructor.Reconstruct(network, new[] { 0, 0 }, 1));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(-2)]
    public void PredecessorIndexOutOfRange_Throws(int bad)
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Throws<InvalidOperationException>(() => PathReconstructor.Reconstruct(network, new[] { -1, bad }, 1));
    }

    [Fact]
    public void InvalidArguments_AreRejected()
    {
        DistributionNetwork network = TestNetworks.Line(2);

        Assert.Throws<ArgumentNullException>(() => PathReconstructor.Reconstruct(null!, new[] { -1, 0 }, 1));
        Assert.Throws<ArgumentNullException>(() => PathReconstructor.Reconstruct(network, null!, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PathReconstructor.Reconstruct(network, new[] { -1, 0 }, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => PathReconstructor.Reconstruct(network, new[] { -1, 0 }, -1));
    }

    [Theory]
    [InlineData(PathReconstructor.MaxRecursiveDepth)]          // recursive version
    [InlineData(PathReconstructor.MaxRecursiveDepth + 1)]      // iterative fallback
    [InlineData(PathReconstructor.MaxRecursiveDepth * 4)]      // iterative fallback
    public void BothStrategies_ProduceTheSamePath(int nodes)
    {
        DistributionNetwork network = TestNetworks.Line(nodes);
        int[] previous = new int[nodes];
        previous[0] = -1;
        for (int i = 1; i < nodes; i++)
        {
            previous[i] = i - 1;
        }

        DistributionNode[] path = PathReconstructor.Reconstruct(network, previous, nodes - 1);

        Assert.Equal(nodes, path.Length);
        for (int i = 0; i < nodes; i++)
        {
            Assert.Equal(i, path[i].Index);
        }
    }
}

/// <summary>Hoja de ruta del transportista (RF-15, RF-16).</summary>
public class RouteSheetBuilderTests
{
    private static readonly DateTime Moment = new(2026, 11, 30, 8, 30, 0);

    [Fact]
    public void BuildLegs_ListsEachRoadWithItsCumulativeDistance()
    {
        DijkstraRouter router = new(TestNetworks.Demo());
        RouteResult route = router.FindShortestPath(0, 4);

        RouteLeg[] legs = RouteSheetBuilder.BuildLegs(route);

        Assert.Equal(2, legs.Length);
        Assert.Equal(8.5, legs[0].LegKm, 9);
        Assert.Equal(8.5, legs[0].CumulativeKm, 9);
        Assert.Equal(6.8, legs[1].LegKm, 9);
        Assert.Equal(15.3, legs[1].CumulativeKm, 9);
        Assert.Equal("N05", legs[1].To.Code);
    }

    [Fact]
    public void CPR08_Sheet_ContainsVehicleOriginDestinationTotalAndTwoLegs()
    {
        using CultureScope culture = new();
        DijkstraRouter router = new(TestNetworks.Demo());
        RouteResult route = router.FindShortestPath(0, 4);
        Vehicle vehicle = new("TRK-001", "Camioneta pickup", 400);

        string sheet = RouteSheetBuilder.Build(route, vehicle, Moment);

        Assert.Contains("HOJA DE RUTA DEL TRANSPORTISTA", sheet);
        Assert.Contains("2026-11-30 08:30", sheet);
        Assert.Contains("TRK-001", sheet);
        Assert.Contains("N01 Almacén Central Frontera", sheet);
        Assert.Contains("N05 Entrega - Col. Guadalupe", sheet);
        Assert.Contains("15.3 km", sheet);
        Assert.Contains("23 min", sheet);
        Assert.Contains("3 nodo(s), 2 tramo(s)", sheet);
        Assert.Contains("Continuar a N02", sheet);
        Assert.Contains("Llegar a N05", sheet);
    }

    [Fact]
    public void Sheet_WithoutVehicle_SaysSo()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        string sheet = RouteSheetBuilder.Build(router.FindShortestPath(0, 4), null, Moment);

        Assert.Contains("sin vehículo asignado", sheet);
    }

    [Fact]
    public void Sheet_WhenThereIsNoRoute_ShowsTheWarningAndReachableNodes()
    {
        DistributionNetwork network = TestNetworks.Demo();
        DistributionNode isolated = network.AddNode("Nodo aislado", NodeType.DeliveryAddress);
        DijkstraRouter router = new(network);

        string sheet = RouteSheetBuilder.Build(router.FindShortestPath(0, isolated.Index), null, Moment);

        Assert.Contains("SIN RUTA", sheet);
        Assert.Contains("6 de 7", sheet);
        Assert.DoesNotContain("Distancia total", sheet);
    }

    [Fact]
    public void Sheet_WhenOriginEqualsDestination_ExplainsThereAreNoLegs()
    {
        DijkstraRouter router = new(TestNetworks.Demo());

        string sheet = RouteSheetBuilder.Build(router.FindShortestPath(2, 2), null, Moment);

        Assert.Contains("mismo nodo", sheet);
        Assert.DoesNotContain("Continuar a", sheet);
    }

    [Fact]
    public void EstimateMinutes_UsesTheAverageSpeed()
    {
        Assert.Equal(60, RouteSheetBuilder.EstimateMinutes(RouteSheetBuilder.AverageSpeedKmh), 9);
        Assert.Equal(0, RouteSheetBuilder.EstimateMinutes(0), 9);
    }

    [Fact]
    public void NullRoute_IsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => RouteSheetBuilder.Build(null!, null, Moment));
        Assert.Throws<ArgumentNullException>(() => RouteSheetBuilder.BuildLegs(null!));
    }

    [Fact]
    public void BuildLegs_OverAPathWithAMissingRoad_ThrowsInvalidOperation()
    {
        DistributionNetwork network = TestNetworks.Demo();
        DistributionNode n01 = network.GetNode(0);
        DistributionNode n06 = network.GetNode(5);   // there is no direct road N01 - N06
        RouteResult corrupted = new(n01, n06, new double[6], new int[6], new[] { n01, n06 }, Array.Empty<DijkstraStep>());

        Assert.Throws<InvalidOperationException>(() => RouteSheetBuilder.BuildLegs(corrupted));
    }

    [Fact]
    public void BlockedRoad_DijkstraFindsAlternateRoute()
    {
        DistributionNetwork network = TestNetworks.Demo();
        DijkstraRouter router = new(network);

        RouteResult normal = router.FindShortestPath(0, 3);
        Assert.True(normal.Found);
        Assert.Equal(12.7, normal.TotalKm, 6);

        network.SetRoadBlocked(1, 3, true);
        RouteResult detour = router.FindShortestPath(0, 3);

        Assert.True(detour.Found);
        Assert.Equal(14.0, detour.TotalKm, 6);
        Assert.Equal(new[] { "N01", "N04" }, detour.Path.Select(n => n.Code).ToArray());
    }

    [Fact]
    public void BlockedRoad_WhenAllAccessCut_ReturnsNotFound()
    {
        DistributionNetwork network = TestNetworks.Demo();
        DijkstraRouter router = new(network);

        network.SetRoadBlocked(2, 5, true);
        RouteResult cut = router.FindShortestPath(0, 5);

        Assert.False(cut.Found);
        Assert.Empty(cut.Path);
    }

    [Fact]
    public void UnblockRoad_AndUnblockAll_RestoreOriginalShortestPath()
    {
        DistributionNetwork network = TestNetworks.Demo();
        DijkstraRouter router = new(network);

        network.SetRoadBlocked(1, 3, true);
        network.SetRoadBlocked(2, 5, true);
        Assert.Equal(2, network.CountBlockedRoads());

        int reopened = network.UnblockAllRoads();
        Assert.Equal(2, reopened);
        Assert.Equal(0, network.CountBlockedRoads());

        RouteResult restored = router.FindShortestPath(0, 3);
        Assert.True(restored.Found);
        Assert.Equal(12.7, restored.TotalKm, 6);
    }
}
