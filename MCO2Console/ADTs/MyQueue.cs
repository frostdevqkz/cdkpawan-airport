using System;

namespace AirportSystem
{
    public class MyQueue<T>
    {
        private readonly T[] _elements;
        private int _front;
        private int _rear;
        private int _count;

        public int Capacity => _elements.Length;
        public int Count => _count;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == Capacity;

        public MyQueue(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            _elements = new T[capacity];
            _front = 0;
            _rear = 0;
            _count = 0;
        }

        public void Enqueue(T item)
        {
            if (IsFull)
                throw new InvalidOperationException("Queue is full.");

            _elements[_rear] = item;
            _rear = (_rear + 1) % Capacity;
            _count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty.");

            T item = _elements[_front];
            _elements[_front] = default;
            _front = (_front + 1) % Capacity;
            _count--;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty.");

            return _elements[_front];
        }
    }
}