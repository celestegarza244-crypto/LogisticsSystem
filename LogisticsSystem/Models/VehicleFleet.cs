using LogisticsSystem.DataStructures;

namespace LogisticsSystem.Models;

/// <summary>Fleet of vehicles stored in a singly linked list (dynamic memory).</summary>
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

    /// <summary>Number of vehicles.</summary>
    public int Count { get; private set; }

    /// <summary>Adds a vehicle at the tail in O(1). Plates must be unique.</summary>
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

    /// <summary>Finds a vehicle by plate, O(n).</summary>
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

    /// <summary>
    /// Best-fit strategy: among the vehicles that can carry the weight, returns the one with the
    /// smallest remaining capacity (keeps the large vehicles free). Returns null when none fits.
    /// </summary>
    public Vehicle? FindBestFit(double weightKg)
    {
        Vehicle? best = null;
        double bestAvailable = double.MaxValue;
        for (Node? n = _head; n is not null; n = n.Next)
        {
            Vehicle candidate = n.Vehicle;
            double available = candidate.AvailableKg;
            if (candidate.CanLoad(weightKg) && available < bestAvailable)
            {
                best = candidate;
                bestAvailable = available;
            }
        }

        return best;
    }

    /// <summary>Largest capacity of the fleet (0 when it is empty).</summary>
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

    /// <summary>Returns the vehicles in insertion order.</summary>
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
