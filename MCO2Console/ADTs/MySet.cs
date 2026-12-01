using System;

namespace AirportSystem
{
    public class MySet<T>
    {
        private readonly T[] _items;
        private int _count;

        public int Capacity => _items.Length;
        public int Count => _count;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == Capacity;

        public MySet(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            _items = new T[capacity];
            _count = 0;
        }

        public bool Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (Contains(item))
                return false;

            if (IsFull)
                throw new InvalidOperationException("Set is full.");

            Append(item);
            return true;
        }

        public bool Contains(T item)
        {
            return IndexOf(item) >= 0;
        }

        public bool Remove(T item)
        {
            int i = IndexOf(item);

            if (i < 0)
                return false;

            _count--;
            _items[i] = _items[_count];
            _items[_count] = default;
            return true;
        }

        public MySet<T> Union(MySet<T> other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            MySet<T> result = new MySet<T>(Math.Max(1, _count + other._count));

            for (int i = 0; i < _count; i++)
                result.Append(_items[i]);

            for (int i = 0; i < other._count; i++)
            {
                if (!Contains(other._items[i]))
                    result.Append(other._items[i]);
            }

            return result;
        }

        public MySet<T> Intersection(MySet<T> other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            MySet<T> result = new MySet<T>(Math.Max(1, Math.Min(_count, other._count)));

            for (int i = 0; i < _count; i++)
            {
                if (other.Contains(_items[i]))
                    result.Append(_items[i]);
            }

            return result;
        }

        public MySet<T> Difference(MySet<T> other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            MySet<T> result = new MySet<T>(Math.Max(1, _count));

            for (int i = 0; i < _count; i++)
            {
                if (!other.Contains(_items[i]))
                    result.Append(_items[i]);
            }

            return result;
        }

        public T[] ToArray()
        {
            T[] copy = new T[_count];
            Array.Copy(_items, copy, _count);
            return copy;
        }

        private void Append(T item)
        {
            _items[_count] = item;
            _count++;
        }

        private int IndexOf(T item)
        {
            if (item == null)
                return -1;

            for (int i = 0; i < _count; i++)
            {
                if (object.Equals(_items[i], item))
                    return i;
            }

            return -1;
        }
    }
}