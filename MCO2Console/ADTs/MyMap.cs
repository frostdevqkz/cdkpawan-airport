using System;

namespace AirportSystem
{
    public class MyMap<TValue>
    {
        private class Node
        {
            public string Key;
            public TValue Value;
            public Node? Next;

            public Node(string key, TValue value, Node? next)
            {
                Key = key;
                Value = value;
                Next = next;
            }
        }

        private Node?[] _buckets;
        private int _count;
        private readonly bool _allowResize;

        public int BucketCount => _buckets.Length;
        public int Count => _count;
        public bool IsEmpty => _count == 0;

        public MyMap(int bucketCount, bool allowResize = true)
        {
            if (bucketCount <= 0)
                throw new ArgumentException("Bucket count must be greater than zero.", nameof(bucketCount));

            _buckets = new Node?[bucketCount];
            _allowResize = allowResize;
        }

        public bool Put(string key, TValue value)
        {
            ValidateKey(key);

            for (Node? current = _buckets[Hash(key, _buckets.Length)]; current != null; current = current.Next)
            {
                if (current.Key == key)
                {
                    current.Value = value;
                    return false;
                }
            }

            if (_allowResize && (_count + 1) * 4 > _buckets.Length * 3)
                Resize(_buckets.Length * 2 + 1);

            int index = Hash(key, _buckets.Length);
            _buckets[index] = new Node(key, value, _buckets[index]);
            _count++;
            return true;
        }

        public TValue Get(string key)
        {
            if (TryGet(key, out TValue value))
                return value;

            throw new InvalidOperationException("Key not found: " + key);
        }

        public bool TryGet(string key, out TValue value)
        {
            ValidateKey(key);

            for (Node? current = _buckets[Hash(key, _buckets.Length)]; current != null; current = current.Next)
            {
                if (current.Key == key)
                {
                    value = current.Value;
                    return true;
                }
            }

            value = default!;
            return false;
        }

        public bool ContainsKey(string key)
        {
            return TryGet(key, out _);
        }

        public bool Remove(string key)
        {
            ValidateKey(key);
            int index = Hash(key, _buckets.Length);

            Node? previous = null;
            for (Node? current = _buckets[index]; current != null; current = current.Next)
            {
                if (current.Key == key)
                {
                    if (previous == null)
                        _buckets[index] = current.Next;
                    else
                        previous.Next = current.Next;

                    _count--;
                    return true;
                }
                previous = current;
            }

            return false;
        }

        public string[] Keys()
        {
            string[] keys = new string[_count];
            int i = 0;

            for (int b = 0; b < _buckets.Length; b++)
                for (Node? current = _buckets[b]; current != null; current = current.Next)
                    keys[i++] = current.Key;

            return keys;
        }

        private void Resize(int newSize)
        {
            Node?[] newBuckets = new Node?[newSize];

            for (int b = 0; b < _buckets.Length; b++)
            {
                Node? current = _buckets[b];
                while (current != null)
                {
                    Node? next = current.Next;
                    int index = Hash(current.Key, newSize);
                    current.Next = newBuckets[index];
                    newBuckets[index] = current;
                    current = next;
                }
            }

            _buckets = newBuckets;
        }

        private static int Hash(string key, int tableSize)
        {
            int hash = 17;

            for (int i = 0; i < key.Length; i++)
                hash = unchecked(hash * 31 + key[i]);

            return (hash & 0x7FFFFFFF) % tableSize;
        }

        private static void ValidateKey(string key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (key.Length == 0)
                throw new ArgumentException("Key cannot be empty.", nameof(key));
        }
    }
}