using System;

namespace AirportSystem
{
    public class MyStack<T>
    {
        private readonly T[] _elements;
        private int _top;   // index of the next free slot

        public int Capacity => _elements.Length;
        public int Count => _top;
        public bool IsEmpty => _top == 0;
        public bool IsFull => _top == Capacity;

        public MyStack(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            _elements = new T[capacity];
            _top = 0;
        }

        public void Push(T item)
        {
            if (IsFull)
                throw new InvalidOperationException("Stack overflow: the stack is full.");

            _elements[_top] = item;
            _top++;
        }

        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack underflow: the stack is empty.");

            _top--;
            T item = _elements[_top];
            _elements[_top] = default;   // going to release all of the stacks
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack underflow: the stack is empty.");

            return _elements[_top - 1];
        }
    }
}