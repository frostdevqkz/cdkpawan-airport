# Debugging and Testing Log

| # | Date | ADT | Test input | Boundary tested | Expected | Observed | Fix |
|---|------|-----|------------|-----------------|----------|----------|-----|
| 1 | | MyQueue | Dequeue on empty queue | Empty queue | Exception | Exception thrown | None needed |
| 2 | | MyQueue | Enqueue into full queue | Full queue | Exception | Exception thrown | None needed |
| 3 | | MyQueue | Enqueue after Dequeue (cap 3) | Wraparound | D stored at index 0 | | |
| 4 | | MyQueue | Constructor with capacity 0 | Invalid argument | ArgumentException | | |