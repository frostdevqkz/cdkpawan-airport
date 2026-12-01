# CdKpawan Airline: Airport Passenger System

A C# console application for **Data Structures and Algorithms** (MCO 1 and MCO 2).
It simulates the ground operations of a **Kidapawan to Davao** flight using data structures built entirely from scratch, with no built-in C# collection classes inside the ADTs.

- **Course:** Data Structures and Algorithms
- **Instructor:** Dion Odessy A. Padua
- **Section:** BSIT 2C

## Scenario

CdKpawan Airline operates flight **CK101 from Kidapawan to Davao**. Staff register bookings, passengers check in (one check-in per passport), pass through security, and board. Standby passengers are ranked by loyalty tier, baggage is loaded onto the aircraft hold, and any booking can be looked up by its PNR code.

## ADT Mapping

| ADT | Airport role | Key operations |
|---|---|---|
| Priority Queue | Standby boarding, ranked by loyalty tier | Enqueue(item, priority), Dequeue, Peek |
| Queue | Security check and luggage drop line | Enqueue, Dequeue, Peek |
| Stack | Aircraft baggage loading (LIFO) | Push, Pop, Peek |
| Set | Passport verification (no duplicate check-ins) | Add, Contains, Remove, Union, Intersection, Difference |
| Map | PNR code to Booking lookup | Put, Get, TryGet, ContainsKey, Remove, Keys |

## Implementation Details

| ADT | Underlying structure | Insert | Remove | Peek / Lookup |
|---|---|---|---|---|
| MyQueue | Circular array | O(1) | O(1) | O(1) |
| MyStack | Array | O(1) | O(1) | O(1) |
| MyPriorityQueue | Binary max-heap in an array | O(log n) | O(log n) | O(1) |
| MySet | Unsorted array, linear search | O(n) | O(n) | O(n) |
| MyMap | Bucket array with linked chains | O(1) average, O(n) worst | O(1) average, O(n) worst | O(1) average, O(n) worst |

### MySet

Backed by a private unsorted array. Duplicates are rejected. `Union`, `Intersection`, and `Difference` return new sets without modifying the originals, each in O(n * m). `ToArray()` returns a copy so the internal array is never exposed.

### MyMap

String keys (PNR codes) are converted to a bucket index by a custom polynomial hash (`hash = hash * 31 + character`). Collisions are handled by **separate chaining**: each bucket holds a linked chain of nodes, and new entries are inserted at the head of the chain. The `Node` class is private to the map.

### Standby Priority Tiers

| Tier | Level |
|---|---|
| Platinum | 3 |
| Gold | 2 |
| Silver | 1 |
| Basic | 0 |

A higher level boards first. Passengers in the same tier board in the order they were added (first come, first served), enforced by an insertion counter inside the heap.

## Domain Models

| Class | Purpose |
|---|---|
| `Passenger` | Name, passport number, loyalty tier |
| `Baggage` | Tag, weight in kg, owner PNR |
| `Flight` | Flight number, origin, destination, departure time |
| `Booking` | PNR, passenger, flight |
| `LoyaltyTier` | Enum: Basic, Silver, Gold, Platinum |

All models are immutable (read-only properties) and validate their input in the constructor.

## Design Rules

- All ADTs are written from scratch (arrays and custom nodes only).
- Internal storage is `private`. Operations are exposed only through public methods and properties.
- Invalid operations (empty, full, null) are handled with explicit exceptions.
- ADTs are generic so they can be reused across the domain classes.

## Console Menu

| Option | Action | ADTs used |
|---|---|---|
| 1 | Register booking | MyMap, MySet |
| 2 | Check in passenger (to security line) | MyMap, MySet, MyQueue |
| 3 | Process next at security | MyQueue |
| 4 | Add standby passenger | MyMap, MySet, MyPriorityQueue |
| 5 | Board next standby passenger | MyPriorityQueue |
| 6 | Load baggage | MyMap, MySet, MyStack |
| 7 | Unload baggage | MyStack |
| 8 | Look up booking by PNR | MyMap |
| 9 | View status | All |
| 10 | Show registered passengers not yet checked in | MySet (Difference) |
| 0 | Exit | None |

## Project Structure

```
cdkpawan-airport/
├── MCO2Console/
│   ├── ADTs/
│   │   ├── MyQueue.cs
│   │   ├── MyStack.cs
│   │   ├── MyPriorityQueue.cs
│   │   ├── MySet.cs
│   │   └── MyMap.cs
│   ├── Models/
│   │   ├── Passenger.cs
│   │   ├── Baggage.cs
│   │   ├── Booking.cs
│   │   ├── Flight.cs
│   │   └── LoyaltyTier.cs
│   ├── Program.cs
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
git clone https://github.com/frostdevqkz/cdkpawan-airport.git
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
- [x] MyMap
- [x] Domain models
- [x] Console menu (all five ADTs integrated)
- [ ] Debugging log complete
- [ ] Recursive vs iterative profiling
- [ ] Technical report (MCO 2)
- [ ] Oral defense slides

## Documentation

- [Debugging and Testing Log](MCO2Console/docs/DebuggingLog.md)