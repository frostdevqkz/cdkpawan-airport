# Debugging and Testing Log

Project: CdKpawan Airline: Airport Passenger System (Kidapawan to Davao)
Legend: Result = PASS if observed matches expected, otherwise FIX.

## A. Bugs found and fixed

| # | Date | File | Problem observed | Cause | Fix |
|---|------|------|------------------|-------|-----|
| B1 | | MyStack.cs / Program.cs | Build failed: CS0246 "MyStack<> could not be found" | MyStack was not in the `AirportSystem` namespace that Program.cs imports | Set `namespace AirportSystem` in MyStack.cs |
| B2 | | MyQueue.cs, MyStack.cs, MySet.cs | Warning CS8601: possible null reference assignment | `_array[i] = default;` on a generic T with nullable checks on | Changed to `default!` (intentional clearing of the slot) |
| B3 | | Program.cs | Nullable warnings on `Console.ReadLine()?.Trim()` | Result can be null but was stored in a non-nullable string | Declared the variables as `string?` |
| B4 | | Repository | `bin/` and `obj/` showed as modified in `git status`; pull refused | Build output was committed before .gitignore existed | `git rm -r --cached` on bin and obj, kept them in .gitignore |
| B5 | | Repository | Push rejected ("fetch first") | Remote had commits that were not on the local copy | `git pull --rebase origin main`, then push |
| B6 | | Program.cs | Earlier self-tests disappeared | Menu version of Program.cs replaced the test version | Boundary cases are now exercised through the menu (section C) |
| B7 | | Flight.cs / Program.cs | Route was hard-coded to Manila | Scenario changed to a Kidapawan to Davao route | Added `Origin` to Flight and updated the constructor call |

## B. ADT boundary tests

| # | Date | ADT | Test input | Boundary tested | Expected | Observed | Result |
|---|------|-----|------------|-----------------|----------|----------|--------|
| 1 | | MyQueue | Dequeue on empty queue | Empty queue | InvalidOperationException | PASS / describe | |
| 2 | | MyQueue | Enqueue into full queue (cap 1) | Full queue | InvalidOperationException | PASS / describe | |
| 3 | | MyQueue | Enqueue A,B,C, Dequeue, Enqueue D (cap 3) | Circular wraparound | D stored at index 0, order B,C,D | PASS / describe | |
| 4 | | MyQueue | Constructor with capacity 0 | Invalid argument | ArgumentException | PASS / describe | |
| 5 | | MyStack | Pop on empty stack | Underflow | InvalidOperationException | PASS / describe | |
| 6 | | MyStack | Peek on empty stack | Underflow | InvalidOperationException | PASS / describe | |
| 7 | | MyStack | Push onto full stack (cap 1) | Overflow | InvalidOperationException | PASS / describe | |
| 8 | | MyStack | Push 3 items, Pop 3 | LIFO order | Last pushed comes out first | PASS / describe | |
| 9 | | MyPriorityQueue | Enqueue Gold1 then Gold2 (same tier) | Tie-break | Gold1 dequeued first | PASS / describe | |
| 10 | | MyPriorityQueue | Enqueue Basic, Gold, Platinum | Ordering | Platinum, Gold, Basic | PASS / describe | |
| 11 | | MyPriorityQueue | Dequeue on empty queue | Empty | InvalidOperationException | PASS / describe | |
| 12 | | MyPriorityQueue | Enqueue into full queue (cap 1) | Full | InvalidOperationException | PASS / describe | |
| 13 | | MySet | Add duplicate value | Uniqueness | Returns false, Count unchanged | PASS / describe | |
| 14 | | MySet | Remove an item, then ToArray | Order after Remove | Last item moves into the gap | PASS / describe | |
| 15 | | MySet | Add null | Null reference | ArgumentNullException | PASS / describe | |
| 16 | | MySet | Add duplicate to a full set | Full + duplicate | Returns false, no exception | PASS / describe | |
| 17 | | MySet | Union, Intersection, Difference of {1,2,3} and {3,4} | Set operations | {1,2,3,4}, {3}, {1,2} | PASS / describe | |
| 18 | | MyMap | Put same key twice | Update vs insert | Second Put returns false, value updated | PASS / describe | |
| 19 | | MyMap | Get a missing key | Key not found | InvalidOperationException | PASS / describe | |
| 20 | | MyMap | Put with empty and null key | Invalid input | ArgumentException / ArgumentNullException | PASS / describe | |
| 21 | | MyMap | 3 keys in a 1-bucket map | Collision handling | All three retrievable | PASS / describe | |
| 22 | | MyMap | Remove middle, then head of a chain | Unlinking | Remaining keys found, Count correct | PASS / describe | |

## C. System-level tests (console menu)

| # | Date | Menu steps | Boundary tested | Expected | Observed | Result |
|---|------|-----------|-----------------|----------|----------|--------|
| S1 | | Option 1 twice with the same PNR | Duplicate PNR | "PNR already exists" | PASS / describe | |
| S2 | | Option 1 twice with the same passport, different PNR | Duplicate passport | "Passport already registered" | PASS / describe | |
| S3 | | Option 2 twice for the same PNR | Double check-in (Set) | Second attempt rejected | PASS / describe | |
| S4 | | Option 2 with an unknown PNR | Map miss | "No booking found" | PASS / describe | |
| S5 | | Option 3 with an empty security line | Empty queue | Error message, no crash | PASS / describe | |
| S6 | | Option 4 for Platinum and Basic, then option 5 twice | Priority order | Platinum boards first | PASS / describe | |
| S7 | | Option 6 for a passenger who has not checked in | Business rule | "Must check in before loading baggage" | PASS / describe | |
| S8 | | Option 6 until the hold is full (10 bags) | Stack overflow | "Stack overflow" error, no crash | PASS / describe | |
| S9 | | Option 7 on an empty hold | Stack underflow | "Stack underflow" error, no crash | PASS / describe | |
| S10 | | Option 10 after some check-ins | Set Difference | Lists only passports not yet checked in | PASS / describe | |
| S11 | | Enter a letter when asked for tier or weight | Input validation | Re-prompts, no crash | PASS / describe | |
| S12 | | Enter an empty name or PNR | Input validation | "Input cannot be empty" | PASS / describe | |