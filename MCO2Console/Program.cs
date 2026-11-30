using AirportSystem;

Console.WriteLine("=== CdKpawan Airline: ADT Tests ===");
Console.WriteLine();

TestQueue();
Console.WriteLine();
TestStack();

// ------------------------------------------------------------
// MyQueue tests
// ------------------------------------------------------------
static void TestQueue()
{
    Console.WriteLine("=== MyQueue Tests ===");

    var q = new MyQueue<string>(3);
    q.Enqueue("A");
    q.Enqueue("B");
    q.Enqueue("C");
    Console.WriteLine($"Full? {q.IsFull}");          // True
    Console.WriteLine($"Dequeue: {q.Dequeue()}");    // A
    q.Enqueue("D");                                  // wraparound
    Console.WriteLine($"Dequeue: {q.Dequeue()}");    // B
    Console.WriteLine($"Dequeue: {q.Dequeue()}");    // C
    Console.WriteLine($"Dequeue: {q.Dequeue()}");    // D
    Console.WriteLine($"Empty? {q.IsEmpty}");        // True

    // Boundary: dequeue from an empty queue
    try { q.Dequeue(); }
    catch (InvalidOperationException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

    // Boundary: enqueue into a full queue
    var small = new MyQueue<int>(1);
    small.Enqueue(1);
    try { small.Enqueue(2); }
    catch (InvalidOperationException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

    // Boundary: invalid capacity
    try { var bad = new MyQueue<int>(0); }
    catch (ArgumentException ex) { Console.WriteLine($"Caught: {ex.Message}"); }
}

// ------------------------------------------------------------
// MyStack tests
// ------------------------------------------------------------
static void TestStack()
{
    Console.WriteLine("=== MyStack Tests ===");

    var s = new MyStack<string>(3);
    s.Push("Bag1");
    s.Push("Bag2");
    s.Push("Bag3");
    Console.WriteLine($"Full? {s.IsFull}");           // True
    Console.WriteLine($"Peek: {s.Peek()}");            // Bag3
    Console.WriteLine($"Pop: {s.Pop()}");              // Bag3
    Console.WriteLine($"Pop: {s.Pop()}");              // Bag2
    Console.WriteLine($"Count: {s.Count}");            // 1
    Console.WriteLine($"Pop: {s.Pop()}");              // Bag1
    Console.WriteLine($"Empty? {s.IsEmpty}");          // True

    // Boundary: underflow
    try { s.Pop(); }
    catch (InvalidOperationException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

    try { s.Peek(); }
    catch (InvalidOperationException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

    // Boundary: overflow
    var tiny = new MyStack<int>(1);
    tiny.Push(1);
    try { tiny.Push(2); }
    catch (InvalidOperationException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

    // Boundary: invalid capacity
    try { var bad = new MyStack<int>(0); }
    catch (ArgumentException ex) { Console.WriteLine($"Caught: {ex.Message}"); }
}