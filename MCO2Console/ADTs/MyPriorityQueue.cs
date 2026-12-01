using System;

namespace AirportSystem
{
    public class MyPriorityQueue<T>
    {
        private struct Node
        {
            public T Item;
            public int Priority;
            public long Order;
        }

        private readonly Node[] _heap;
        private int _count;
        private long _order;

        public int Capacity => _heap.Length;
        public int Count => _count;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == Capacity;

        public MyPriorityQueue(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            _heap = new Node[capacity];
            _count = 0;
            _order = 0;
        }

        public void Enqueue(T item, int priority)
        {
            if (IsFull)
                throw new InvalidOperationException("Priority queue is full.");

            _heap[_count] = new Node { Item = item, Priority = priority, Order = _order++ };
            SiftUp(_count);
            _count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Priority queue is empty.");

            T item = _heap[0].Item;
            _count--;
            _heap[0] = _heap[_count];
            _heap[_count] = default;

            if (_count > 0)
                SiftDown(0);

            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Priority queue is empty.");

            return _heap[0].Item;
        }

        private bool Outranks(int a, int b)
        {
            if (_heap[a].Priority != _heap[b].Priority)
                return _heap[a].Priority > _heap[b].Priority;

            return _heap[a].Order < _heap[b].Order;
        }

        private void Swap(int a, int b)
        {
            Node temp = _heap[a];
            _heap[a] = _heap[b];
            _heap[b] = temp;
        }

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (!Outranks(i, parent))
                    break;

                Swap(i, parent);
                i = parent;
            }
        }

        private void SiftDown(int i)
        {
            while (true)
            {
                int left = 2 * i + 1;
                int right = left + 1;
                int best = i;

                if (left < _count && Outranks(left, best))
                    best = left;

                if (right < _count && Outranks(right, best))
                    best = right;

                if (best == i)
                    break;

                Swap(i, best);
                i = best;
            }
        }
    }
}