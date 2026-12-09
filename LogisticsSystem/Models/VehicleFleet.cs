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
