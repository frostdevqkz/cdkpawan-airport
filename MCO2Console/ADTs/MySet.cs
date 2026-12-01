using System;

namespace AirportSystem
{
    public class MySet<T> where T : notnull
    {
        private class Node
        {
            public T Item;
            public Node? Next;

            public Node(T item, Node? next)
            {
                Item = item;
                Next = next;
            }
        }

        private readonly Node?[] _buckets;
        private readonly int _capacity;
        private int _count;

        public int Capacity => _capacity;
        public int Count => _count;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == _capacity;

        public MySet(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            _capacity = capacity;
            _buckets = new Node?[capacity];
        }

        public bool Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (Contains(item))
                return false;

            if (IsFull)
                throw new InvalidOperationException("Set is full.");

            Insert(item);
            return true;
        }

        public bool Contains(T item)
        {
            if (item == null)
                return false;

            for (Node? n = _buckets[IndexFor(item)]; n != null; n = n.Next)
            {
                if (n.Item.Equals(item))
                    return true;
            }

            return false;
        }

        public bool Remove(T item)
        {
            if (item == null)
                return false;

            int index = IndexFor(item);
            Node? previous = null;

            for (Node? n = _buckets[index]; n != null; n = n.Next)
            {
                if (n.Item.Equals(item))
                {
                    if (previous == null)
                        _buckets[index] = n.Next;
                    else
                        previous.Next = n.Next;

                    _count--;
                    return true;
                }
                previous = n;
            }

            return false;
        }

        public MySet<T> Union(MySet<T> other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            int size = _count;
            for (int b = 0; b < other._buckets.Length; b++)
                for (Node? n = other._buckets[b]; n != null; n = n.Next)
                    if (!Contains(n.Item))
                        size++;

            MySet<T> result = new MySet<T>(Math.Max(1, size));

            for (int b = 0; b < _buckets.Length; b++)
                for (Node? n = _buckets[b]; n != null; n = n.Next)
                    result.Insert(n.Item);

            for (int b = 0; b < other._buckets.Length; b++)
                for (Node? n = other._buckets[b]; n != null; n = n.Next)
                    if (!Contains(n.Item))
                        result.Insert(n.Item);

            return result;
        }

        public MySet<T> Intersection(MySet<T> other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            MySet<T> small = _count <= other._count ? this : other;
            MySet<T> large = ReferenceEquals(small, this) ? other : this;

            return Filter(small, large, true);
        }

        public MySet<T> Difference(MySet<T> other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return Filter(this, other, false);
        }

        public T[] ToArray()
        {
            T[] copy = new T[_count];
            int i = 0;

            for (int b = 0; b < _buckets.Length; b++)
                for (Node? n = _buckets[b]; n != null; n = n.Next)
                    copy[i++] = n.Item;

            return copy;
        }

        private static MySet<T> Filter(MySet<T> source, MySet<T> lookup, bool keepWhenFound)
        {
            int size = 0;
            for (int b = 0; b < source._buckets.Length; b++)
                for (Node? n = source._buckets[b]; n != null; n = n.Next)
                    if (lookup.Contains(n.Item) == keepWhenFound)
                        size++;

            MySet<T> result = new MySet<T>(Math.Max(1, size));

            for (int b = 0; b < source._buckets.Length; b++)
                for (Node? n = source._buckets[b]; n != null; n = n.Next)
                    if (lookup.Contains(n.Item) == keepWhenFound)
                        result.Insert(n.Item);

            return result;
        }

        private void Insert(T item)
        {
            int index = IndexFor(item);
            _buckets[index] = new Node(item, _buckets[index]);
            _count++;
        }

        private int IndexFor(T item)
        {
            return (item.GetHashCode() & 0x7FFFFFFF) % _buckets.Length;
        }
    }
}