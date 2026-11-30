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
| Priority Queue | Standby boarding, ranked by loyalty tier | Insert, ExtractHighest |
| Queue | Security check and luggage drop line | Enqueue, Dequeue, Peek |
| Stack | Aircraft baggage loading (LIFO) | Push, Pop, Peek |
| Set | Passport verification (no duplicate check-ins) | Add, Contains, Union, Intersection, Difference |
| Map | PNR code to Booking lookup | Put, Get, Remove, ContainsKey |

## Design Rules

- All ADTs are written from scratch (arrays and custom nodes only).
- Internal storage is `private`. Operations are exposed only through public methods and properties.
- Invalid operations (empty, full, null) are handled with explicit exceptions.
- ADTs are generic so they can be reused across the domain classes.

## Project Structure

```
mco1-dsa/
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
cd mco1-dsa/MCO2Console
dotnet build
dotnet run
```

## Progress

- [x] Project setup
- [x] MyQueue
- [ ] MyStack
- [ ] MyPriorityQueue
- [ ] MySet
- [ ] MyMap
- [ ] Domain models
- [ ] Console menu
- [ ] Debugging log complete
- [ ] Technical report (MCO 2)

## Documentation

- [Debugging and Testing Log](docs/DebuggingLog.md)