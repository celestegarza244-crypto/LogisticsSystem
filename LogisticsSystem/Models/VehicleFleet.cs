using LogisticsSystem.DataStructures;

namespace LogisticsSystem.Models;

public sealed class VehicleFleet
{
    private sealed class Node
    {
        public readonly Vehicle Vehicle;
        public Node? Next;

        public Node(Vehicle vehicle) => Vehicle = vehicle;
    }

    private Node? _head;
    private Node? _tail;

    public int Count { get; private set; }

    // Alta de unidad en lista enlazada sin duplicar placa
    public void Add(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        if (FindByPlate(vehicle.Plate) is not null)
        {
            throw new DuplicateKeyException(vehicle.Plate);
        }

        Node node = new(vehicle);
        if (_tail is null)
        {
            _head = node;
        }
        else
        {
            _tail.Next = node;
        }

        _tail = node;
        Count++;
    }

    public Vehicle? FindByPlate(string plate)
    {
        ArgumentNullException.ThrowIfNull(plate);
        string normalized = plate.Trim().ToUpperInvariant();
        for (Node? n = _head; n is not null; n = n.Next)
        {
            if (n.Vehicle.Plate == normalized)
            {
                return n.Vehicle;
            }
        }

        return null;
    }

    // Selección Best-Fit: elige la unidad donde quepa el pedido dejando el menor espacio libre
    public Vehicle? FindBestFit(double weightKg, double volumeM3 = 0)
    {
        Vehicle? best = null;
        double bestTightness = double.MaxValue;
        for (Node? n = _head; n is not null; n = n.Next)
        {
            Vehicle candidate = n.Vehicle;
            if (!candidate.CanLoad(weightKg, volumeM3))
            {
                continue;
            }

            double remWeightRatio = (candidate.AvailableKg - weightKg) / candidate.CapacityKg;
            double remVolumeRatio = candidate.CapacityM3 > 0
                ? (candidate.AvailableM3 - volumeM3) / candidate.CapacityM3
                : remWeightRatio;
            double tightness = Math.Min(remWeightRatio, remVolumeRatio);

            if (tightness < bestTightness)
            {
                best = candidate;
                bestTightness = tightness;
            }
        }

        return best;
    }

    public double MaxCapacityKg
    {
        get
        {
            double max = 0;
            for (Node? n = _head; n is not null; n = n.Next)
            {
                if (n.Vehicle.CapacityKg > max)
                {
                    max = n.Vehicle.CapacityKg;
                }
            }

            return max;
        }
    }

    public double MaxCapacityM3
    {
        get
        {
            double max = 0;
            for (Node? n = _head; n is not null; n = n.Next)
            {
                if (n.Vehicle.CapacityM3 > max)
                {
                    max = n.Vehicle.CapacityM3;
                }
            }

            return max;
        }
    }

    // Verifica si al menos un vehículo de la flota soporta el peso y volumen totales del pedido
    public bool CanAnyVehicleCarry(double totalWeightKg, double totalVolumeM3)
    {
        for (Node? n = _head; n is not null; n = n.Next)
        {
            Vehicle v = n.Vehicle;
            if (totalWeightKg <= v.CapacityKg + 1e-9 && totalVolumeM3 <= v.CapacityM3 + 1e-9)
            {
                return true;
            }
        }

        return false;
    }

    // Bloquea pedidos que superen la capacidad máxima de peso o volumen de la flota
    public void EnsureOrderFitsCapacity(double totalWeightKg, double totalVolumeM3)
    {
        if (Count == 0)
        {
            throw new InvalidOperationException(
                "No hay vehículos registrados en la flota. Agrega al menos una unidad en «Red y Unidades» antes de crear pedidos.");
        }

        if (!CanAnyVehicleCarry(totalWeightKg, totalVolumeM3))
        {
            throw new InvalidOperationException(
                $"El pedido ({totalWeightKg:0.##} kg y {totalVolumeM3:0.###} m³) supera la capacidad máxima de la flota " +
                $"(máximo {MaxCapacityKg:0.##} kg y {MaxCapacityM3:0.##} m³ en un solo vehículo).");
        }
    }

    public Vehicle[] ToArray()
    {
        Vehicle[] result = new Vehicle[Count];
        int i = 0;
        for (Node? n = _head; n is not null; n = n.Next)
        {
            result[i] = n.Vehicle;
            i++;
        }

        return result;
    }
}
