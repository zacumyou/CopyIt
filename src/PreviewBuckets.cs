using System.Collections.Generic;

namespace CopyIt
{
    // One index per preview validation pass. Only an exactly matched candidate is consumed.
    internal sealed class PreviewBuckets<TKey>
    {
        private readonly Dictionary<TKey,int> heads = new Dictionary<TKey,int>();
        private int[] next = System.Array.Empty<int>();

        internal void Reset(int capacity)
        {
            heads.Clear();
            if(next.Length < capacity) next = new int[capacity];
        }

        internal void Add(TKey key, int index)
        {
            next[index] = First(key);
            heads[key] = index;
        }

        internal int First(TKey key) => heads.TryGetValue(key,out var head) ? head : -1;
        internal int Next(int index) => next[index];

        internal void Consume(TKey key, int previous, int index)
        {
            if(previous >= 0) next[previous] = next[index];
            else heads[key] = next[index];
        }
    }
}
