using AirportSystem;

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

// Boundary: dequeue from empty queue
try { q.Dequeue(); }
catch (InvalidOperationException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

// Boundary: enqueue into full queue
var small = new MyQueue<int>(1);
small.Enqueue(1);
try { small.Enqueue(2); }
catch (InvalidOperationException ex) { Console.WriteLine($"Caught: {ex.Message}"); }