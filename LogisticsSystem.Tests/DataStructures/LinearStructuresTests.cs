namespace LogisticsSystem.Tests.DataStructures;

/// <summary>Pila enlazada (Fase 3): LIFO, pila vacía y limpieza.</summary>
public class LinkedStackTests
{
    [Fact]
    public void NewStack_IsEmpty()
    {
        LinkedStack<int> stack = new();

        Assert.True(stack.IsEmpty);
        Assert.Equal(0, stack.Count);
    }

    [Fact]
    public void Pop_ReturnsElementsInLifoOrder()
    {
        LinkedStack<int> stack = new();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Assert.Equal(3, stack.Pop());
        Assert.Equal(2, stack.Pop());
        Assert.Equal(1, stack.Pop());
        Assert.True(stack.IsEmpty);
    }

    [Fact]
    public void Pop_OnEmptyStack_ThrowsEmptyStructureException()
    {
        LinkedStack<int> stack = new();

        Assert.Throws<EmptyStructureException>(() => stack.Pop());
    }

    [Fact]
    public void Peek_OnEmptyStack_ThrowsEmptyStructureException()
    {
        LinkedStack<string> stack = new();

        Assert.Throws<EmptyStructureException>(() => stack.Peek());
    }

    [Fact]
    public void Peek_DoesNotRemoveTheElement()
    {
        LinkedStack<int> stack = new();
        stack.Push(7);

        Assert.Equal(7, stack.Peek());
        Assert.Equal(1, stack.Count);
    }

    [Fact]
    public void PopAfterEmptying_ThrowsAgain()
    {
        LinkedStack<int> stack = new();
        stack.Push(1);
        stack.Pop();

        Assert.Throws<EmptyStructureException>(() => stack.Pop());
    }

    [Fact]
    public void Clear_RemovesEveryElement()
    {
        LinkedStack<int> stack = new();
        for (int i = 0; i < 100; i++)
        {
            stack.Push(i);
        }

        stack.Clear();

        Assert.True(stack.IsEmpty);
        Assert.Equal(0, stack.Count);
        Assert.Throws<EmptyStructureException>(() => stack.Peek());
    }

    [Fact]
    public void ToArray_ReturnsTopFirst_AndDoesNotAlterTheStack()
    {
        LinkedStack<int> stack = new();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Assert.Equal(new[] { 3, 2, 1 }, stack.ToArray());
        Assert.Equal(3, stack.Count);
    }

    [Fact]
    public void LargeStack_NeverOverflows()
    {
        LinkedStack<int> stack = new();
        for (int i = 0; i < 200_000; i++)
        {
            stack.Push(i);
        }

        Assert.Equal(200_000, stack.Count);
        Assert.Equal(199_999, stack.Pop());
    }

    [Fact]
    public void EmptyStructureException_IsAnInvalidOperationException()
    {
        EmptyStructureException ex = new("pila");

        Assert.IsAssignableFrom<InvalidOperationException>(ex);
        Assert.Contains("pila", ex.Message);
    }
}

/// <summary>Cola de prioridad con heap binario (Fase 3).</summary>
public class BinaryHeapPriorityQueueTests
{
    [Fact]
    public void Dequeue_ReturnsSmallestFirst()
    {
        BinaryHeapPriorityQueue<int> queue = new();
        foreach (int value in new[] { 5, 3, 8, 1, 9, 2 })
        {
            queue.Enqueue(value);
        }

        int[] output = new int[6];
        for (int i = 0; i < output.Length; i++)
        {
            output[i] = queue.Dequeue();
        }

        Assert.Equal(new[] { 1, 2, 3, 5, 8, 9 }, output);
    }

    [Fact]
    public void Dequeue_OnEmptyQueue_ThrowsEmptyStructureException()
    {
        BinaryHeapPriorityQueue<int> queue = new();

        Assert.Throws<EmptyStructureException>(() => queue.Dequeue());
    }

    [Fact]
    public void Peek_OnEmptyQueue_ThrowsEmptyStructureException()
    {
        BinaryHeapPriorityQueue<int> queue = new();

        Assert.Throws<EmptyStructureException>(() => queue.Peek());
    }

    [Fact]
    public void Constructor_RejectsNonPositiveCapacity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BinaryHeapPriorityQueue<int>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BinaryHeapPriorityQueue<int>(-5));
    }

    [Fact]
    public void Queue_GrowsBeyondItsInitialCapacity()
    {
        BinaryHeapPriorityQueue<int> queue = new(1);
        for (int i = 1000; i > 0; i--)
        {
            queue.Enqueue(i);
        }

        Assert.Equal(1000, queue.Count);
        Assert.Equal(1, queue.Dequeue());
    }

    [Fact]
    public void DuplicatePriorities_AreAllReturned()
    {
        BinaryHeapPriorityQueue<int> queue = new();
        queue.Enqueue(2);
        queue.Enqueue(2);
        queue.Enqueue(2);

        Assert.Equal(2, queue.Dequeue());
        Assert.Equal(2, queue.Dequeue());
        Assert.Equal(2, queue.Dequeue());
        Assert.True(queue.IsEmpty);
    }

    [Fact]
    public void Remove_TakesOutAnElementAndKeepsTheHeapValid()
    {
        BinaryHeapPriorityQueue<int> queue = new();
        for (int i = 1; i <= 20; i++)
        {
            queue.Enqueue(i);
        }

        Assert.True(queue.Remove(7));
        Assert.False(queue.Remove(7));
        Assert.False(queue.Remove(999));

        int previous = int.MinValue;
        int count = 0;
        while (!queue.IsEmpty)
        {
            int current = queue.Dequeue();
            Assert.True(current > previous);
            Assert.NotEqual(7, current);
            previous = current;
            count++;
        }

        Assert.Equal(19, count);
    }

    [Fact]
    public void Remove_OfTheLastStoredElement_Works()
    {
        BinaryHeapPriorityQueue<int> queue = new();
        queue.Enqueue(1);

        Assert.True(queue.Remove(1));
        Assert.True(queue.IsEmpty);
    }

    [Fact]
    public void ToSortedArray_DoesNotAlterTheQueue()
    {
        BinaryHeapPriorityQueue<int> queue = new();
        queue.Enqueue(3);
        queue.Enqueue(1);
        queue.Enqueue(2);

        Assert.Equal(new[] { 1, 2, 3 }, queue.ToSortedArray());
        Assert.Equal(3, queue.Count);
        Assert.Equal(1, queue.Peek());
    }

    [Fact]
    public void Clear_EmptiesTheQueue_AndItCanBeReused()
    {
        BinaryHeapPriorityQueue<int> queue = new();
        queue.Enqueue(1);
        queue.Enqueue(2);

        queue.Clear();

        Assert.True(queue.IsEmpty);
        queue.Enqueue(9);
        Assert.Equal(9, queue.Dequeue());
    }

    [Fact]
    public void RandomData_ComesOutSorted()
    {
        Random random = new(42);
        BinaryHeapPriorityQueue<int> queue = new();
        for (int i = 0; i < 5000; i++)
        {
            queue.Enqueue(random.Next(0, 1000));
        }

        int previous = int.MinValue;
        while (!queue.IsEmpty)
        {
            int current = queue.Dequeue();
            Assert.True(current >= previous);
            previous = current;
        }
    }
}

/// <summary>Arreglo dinámico propio (base de listas internas).</summary>
public class DynamicArrayTests
{
    [Fact]
    public void Add_GrowsTheCapacityByDoubling()
    {
        DynamicArray<int> array = new(2);
        array.Add(1);
        array.Add(2);
        Assert.Equal(2, array.Capacity);

        array.Add(3);

        Assert.Equal(4, array.Capacity);
        Assert.Equal(3, array.Count);
        Assert.Equal(new[] { 1, 2, 3 }, array.ToArray());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    [InlineData(5)]
    public void Indexer_OutOfRange_Throws(int index)
    {
        DynamicArray<int> array = new();
        array.Add(10);   // only index 0 is valid

        Assert.Throws<ArgumentOutOfRangeException>(() => array[index]);
    }

    [Fact]
    public void Indexer_Set_ReplacesTheElement()
    {
        DynamicArray<string> array = new();
        array.Add("a");

        array[0] = "b";

        Assert.Equal("b", array[0]);
    }

    [Fact]
    public void RemoveAt_ShiftsTheFollowingElements()
    {
        DynamicArray<int> array = new();
        for (int i = 1; i <= 4; i++)
        {
            array.Add(i);
        }

        array.RemoveAt(1);

        Assert.Equal(new[] { 1, 3, 4 }, array.ToArray());
        Assert.Throws<ArgumentOutOfRangeException>(() => array.RemoveAt(3));
    }

    [Fact]
    public void Clear_LeavesAnEmptyArrayThatCanBeReused()
    {
        DynamicArray<int> array = new();
        array.Add(1);
        array.Add(2);

        array.Clear();

        Assert.Equal(0, array.Count);
        array.Add(5);
        Assert.Equal(5, array[0]);
    }

    [Fact]
    public void Constructor_RejectsNonPositiveCapacity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DynamicArray<int>(0));
    }
}

/// <summary>Buffers de recepción estático y dinámico (Fase 2): desbordamiento, vuelta circular y orden FIFO.</summary>
public class ReceivingBufferTests
{
    [Fact]
    public void StaticBuffer_RejectsAnElementWhenFull_WithoutThrowing()
    {
        StaticBuffer<int> buffer = new(2);

        Assert.True(buffer.TryEnqueue(1));
        Assert.True(buffer.TryEnqueue(2));
        Assert.True(buffer.IsFull);
        Assert.False(buffer.TryEnqueue(3));
        Assert.Equal(2, buffer.Count);
        Assert.Equal(new[] { 1, 2 }, buffer.ToArray());
    }

    [Fact]
    public void StaticBuffer_ReusesFreedSlots_WrappingAround()
    {
        StaticBuffer<int> buffer = new(3);
        buffer.TryEnqueue(1);
        buffer.TryEnqueue(2);
        buffer.TryEnqueue(3);

        Assert.Equal(1, buffer.Dequeue());
        Assert.True(buffer.TryEnqueue(4));

        Assert.Equal(new[] { 2, 3, 4 }, buffer.ToArray());
        Assert.Equal(3, buffer.Capacity);
    }

    [Fact]
    public void Dequeue_AndPeek_OnEmptyBuffer_ThrowEmptyStructureException()
    {
        StaticBuffer<int> buffer = new(2);

        Assert.Throws<EmptyStructureException>(() => buffer.Dequeue());
        Assert.Throws<EmptyStructureException>(() => buffer.Peek());
    }

    [Fact]
    public void Remove_KeepsTheOrderOfTheRest()
    {
        StaticBuffer<int> buffer = new(4);
        buffer.TryEnqueue(1);
        buffer.TryEnqueue(2);
        buffer.TryEnqueue(3);
        buffer.Dequeue();
        buffer.TryEnqueue(4);

        Assert.True(buffer.Remove(3));
        Assert.False(buffer.Remove(99));

        Assert.Equal(new[] { 2, 4 }, buffer.ToArray());
    }

    [Fact]
    public void Constructors_RejectInvalidCapacities()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new StaticBuffer<int>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DynamicBuffer<int>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DynamicBuffer<int>(10, 5));
    }

    [Fact]
    public void DynamicBuffer_GrowsAndKeepsFifoOrderAcrossAWrap()
    {
        DynamicBuffer<int> buffer = new(3, 100);
        buffer.TryEnqueue(1);
        buffer.TryEnqueue(2);
        buffer.TryEnqueue(3);
        buffer.Dequeue();
        buffer.TryEnqueue(4);   // wraps around inside the array

        Assert.True(buffer.TryEnqueue(5));   // full -> the array doubles

        Assert.Equal(6, buffer.Capacity);
        Assert.Equal(new[] { 2, 3, 4, 5 }, buffer.ToArray());
    }

    [Fact]
    public void DynamicBuffer_StopsAtItsSafetyLimit()
    {
        DynamicBuffer<int> buffer = new(2, 4);

        Assert.True(buffer.TryEnqueue(1));
        Assert.True(buffer.TryEnqueue(2));
        Assert.False(buffer.IsFull);
        Assert.True(buffer.TryEnqueue(3));
        Assert.True(buffer.TryEnqueue(4));

        Assert.True(buffer.IsFull);
        Assert.False(buffer.TryEnqueue(5));
        Assert.Equal(4, buffer.Capacity);
        Assert.Equal(4, buffer.MaxCapacity);
    }

    [Fact]
    public void BufferKinds_AreReportedForTheUi()
    {
        Assert.Equal("Estático", new StaticBuffer<int>(1).Kind);
        Assert.Equal("Dinámico", new DynamicBuffer<int>().Kind);
    }

    [Fact]
    public void EstimatedMemory_FollowsTheArrayHeaderPlusSlots()
    {
        StaticBuffer<string> buffer = new(10);

        Assert.Equal(24 + 10L * IntPtr.Size, buffer.EstimatedMemoryBytes);
    }

    [Fact]
    public void StaticBuffer_NeverGrows_UnderRepeatedUse()
    {
        StaticBuffer<int> buffer = new(5);
        for (int round = 0; round < 1000; round++)
        {
            Assert.True(buffer.TryEnqueue(round));
            Assert.Equal(round, buffer.Dequeue());
        }

        Assert.Equal(5, buffer.Capacity);
        Assert.True(buffer.IsEmpty);
    }
}
