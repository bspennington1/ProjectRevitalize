using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProjectRevitalize
{
    sealed class BetterList2<T> : List<T>
    {
        public BetterList2() : base()
        {
        }
        /// <summary>
        /// Removes the last element of the list, and returns the removed item.
        /// </summary>
        /// <returns>Last item in the list</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public T Pop()
        {
            if (this.Count == 0)
            {
                throw new InvalidOperationException("Cannot pop from an empty list.");
            }
            int i = this.Count - 1;
            T item = this[i];
            this.RemoveAt(i);
            return item;
        }
        /// <summary>
        /// This returns true if the list is empty
        /// </summary>
        public bool Empty
        {
            get
            {
                return this.Count == 0;
            }
        }
        /// <summary>
        /// Returns true if there's items in the list
        /// </summary>
        public bool HasItems
        {
            get
            {
                return this.Count > 0;
            }
        }
        /// <summary>
        /// Adds any number of items to the list and returns the new count
        /// </summary>
        /// <param name="items">List of Items</param>
        /// <returns></returns>
        public int Push(params T[] items)
        {
            foreach (T item in items)
            {
                this.Add(item);
            }
            return this.Count;
        }
        /// <summary>
        /// Removes the first item of a list and returns it.
        /// </summary>
        /// <returns>First item in the list</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public T Shift()
        {
            if (this.Count == 0) throw new InvalidOperationException("Cannot shift from an empty list.");
            T item = this[0];
            this.RemoveAt(0);
            return item;
        }
        /// <summary>
        /// Replaces values in the list with a specific value from a start index
        /// </summary>
        /// <param name="value"></param>
        /// <param name="start"></param>
        public void Fill(T value,int start=0)
        {
            if (start < 0 || start >= this.Count)
                throw new ArgumentOutOfRangeException(nameof(start));
            for (int i = start; i < this.Count; i++)
            {
                this[i] = value;
            }
        }
        /// <summary>
        /// Replaces values in the list with a specific value from a start index for a specified amount of items
        /// </summary>
        /// <param name="value"></param>
        /// <param name="start"></param>
        /// <param name="length"></param>
        public void Fill(T value,int start,int length)
        {
            if (start < 0 || start >= this.Count)
                throw new ArgumentOutOfRangeException(nameof(start));

            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));
            if ((length+start)>this.Count) length=this.Count;
            for (int i=start; i<start+length;i++)
            {
                this[i] = value;
            }
        }
        /// <summary>
        /// Copies part of the list to another location in the list
        /// </summary>
        /// <param name="list"></param>
        /// <param name="target"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public void CopyWithin(int target, int start, int? end = null)
        {
            int count = this.Count;
            if (count == 0) return;

            // Handle negative indices
            if (target < 0) target = Math.Max(count + target, 0);
            if (start < 0) start = Math.Max(count + start, 0);
            int stop = end.HasValue ? end.Value : count;
            if (stop < 0) stop = Math.Max(count + stop, 0);

            // Clamp to bounds
            target = Math.Min(target, count);
            start = Math.Min(start, count);
            stop = Math.Min(stop, count);

            int length = stop - start;
            if (length <= 0 || target >= count || start >= count) return;

            // Determine direction to avoid overwriting
            if (target < start)
            {
                // Forward copy
                for (int i = 0; i < length && (target + i) < count && (start + i) < count; i++)
                {
                    this[target + i] = this[start + i];
                }
            }
            else
            {
                // Backward copy
                for (int i = length - 1; i >= 0 && (target + i) < count && (start + i) < count; i--)
                {
                    this[target + i] = this[start + i];
                }
            }
        }
        /// <summary>
        /// Combines this list to other lists
        /// </summary>
        /// <param name="items"></param>
        /// <returns>List<typeparamref name="T"/></returns>
        public BetterList2<T> Concat(params BetterList2<T>[] items)
        {
            if (items == null) return this;
            BetterList2<T> list = new BetterList2<T>();
            foreach(T item in this) { list.Add(item); }
            foreach(BetterList2<T> lis in items)
                foreach(T item in lis)
                    list.Add(item);
            return list;
        }
        /// <summary>
        /// Returns if an item exists in the list giving a start index
        /// </summary>
        /// <param name="value"></param>
        /// <param name="fromIndex"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public bool Includes(T value,int fromIndex=0)
        {
            if (fromIndex < 0||fromIndex>this.Count) throw new ArgumentOutOfRangeException();
            if (fromIndex==0) return this.Contains(value);
            for (int i=fromIndex;i<this.Count;i++)
            {
                if (this[i].Equals(value)) return true;
            }
            return false;
        }
    }
}
