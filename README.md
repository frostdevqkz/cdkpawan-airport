# CdKpawan Airline: Airport Passenger System

A C# console application for **Data Structures and Algorithms** (MCO 1 and MCO 2).
It simulates an airport's ground operations using data structures built entirely from scratch, with no built-in C# collection classes inside the ADTs.

- **Course:** Data Structures and Algorithms
- **Instructor:** Dion Odessy A. Padua
- **Section:** BSIT 2C

## Scenario

CdKpawan Airline passengers check in, pass through security, board (with standby passengers ranked by loyalty tier), and have their baggage loaded onto the aircraft. Staff can look up any booking by its PNR code.

## ADT Mapping

| ADT | Airport role | Key operations |
|---|---|---|
| Priority Queue | Standby boarding, ranked by loyalty tier | Enqueue(item, priority), Dequeue, Peek |
| Queue | Security check and luggage drop line | Enqueue, Dequeue, Peek |
| Stack | Aircraft baggage loading (LIFO) | Push, Pop, Peek |
| Set | Passport verification (no duplicate check-ins) | Add, Contains, Union, Intersection, Difference |
| Map | PNR code to Booking lookup | Put, Get, Remove, ContainsKey |

## Implementation Details

| ADT | Underlying structure | Enqueue / Push | Dequeue / Pop | Peek |
|---|---|---|---|---|
| MyQueue | Circular array | O(1) | O(1) | O(1) |
| MyStack | Array | O(1) | O(1) | O(1) |
| MyPriorityQueue | Binary max-heap in an array | O(log n) | O(log n) | O(1) |

### MySet

Backed by a private unsorted array with linear search. Duplicates are rejected, and `Union`, `Intersection`, and `Difference` return new sets without modifying the originals.

| Operation | Time |
|---|---|
| Add | O(n) |
| Contains | O(n) |
| Remove | O(n) |
| Union, Intersection, Difference | O(n * m) |

### Standby Priority Tiers

| Tier | Level |
|---|---|
| Platinum | 3 |
| Gold | 2 |
| Silver | 1 |
| Basic | 0 |

A higher level boards first. Passengers in the same tier board in the order they were added (first come, first served), enforced by an insertion counter inside the heap.

## Design Rules

- All ADTs are written from scratch (arrays and custom nodes only).
- Internal storage is `private`. Operations are exposed only through public methods and properties.
- Invalid operations (empty, full, null) are handled with explicit exceptions.
- ADTs are generic so they can be reused across the domain classes.

## Console Menu

| Option | Action | ADT used |
|---|---|---|
| 1 | Add passenger to security line | MyQueue |
| 2 | Process next at security | MyQueue |
| 3 | Load baggage | MyStack |
| 4 | Unload baggage | MyStack |
| 5 | Add standby passenger | MyPriorityQueue |
| 6 | Board next standby passenger | MyPriorityQueue |
| 7 | View status | All |
| 0 | Exit | None |

## Project Structure

```
cdkpawan-airport/
├── MCO2Console/
│   ├── ADTs/          Custom data structures
│   ├── Models/        Passenger, Baggage, Booking, Flight
│   ├── Program.cs     Console menu and entry point
│   └── MCO2Console.csproj
├── docs/
│   └── DebuggingLog.md
└── README.md
```

## Requirements

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) or later
- Visual Studio Code with the C# Dev Kit extension

## How to Run

```bash
git clone https://github.com/frostdevqkz/mco1-dsa.git
cd cdkpawan-airport/MCO2Console
dotnet build
dotnet run
```

## Progress

- [x] Project setup
- [x] MyQueue
- [x] MyStack
- [x] MyPriorityQueue
- [x] MySet
- [ ] MyMap
- [ ] Domain models
- [x] Console menu (queue, stack, and priority queue operations)
- [ ] Debugging log complete
- [ ] Technical report (MCO 2)

## Documentation

- [Debugging and Testing Log](docs/DebuggingLog.md)