using System;
using System.Collections.Generic;
using System.Linq;

//This code is licensed under the GNU GPL license and may be freely distributed and re-used for private and commercial purposes.
//Author: Brandon Pennington

namespace ProjectRevitalize
{
    /// <summary>
    /// A JavaScript-style array implementation in C# with extended array methods.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    public class BetterList<T> : List<T>
    {
        /// <summary>
        /// Initializes a new empty BetterList.
        /// </summary>
        public BetterList() : base() {
            
        }

        /// <summary>
        /// Initializes a new BetterList containing the elements of the specified collection.
        /// </summary>
        /// <param name="collection">Collection of elements to copy into the list.</param>
        public BetterList(IEnumerable<T> collection) : base(collection) { }

        // ----------------------------
        // Stack/Queue Methods
        // ----------------------------

        /// <summary>
        /// Removes the last element from the list and returns it.
        /// </summary>
        /// <returns>The removed last element.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the list is empty.</exception>
        public T Pop()
        {
            if (Count == 0) throw new InvalidOperationException("Cannot pop from an empty list.");
            int i = Count - 1;
            T item = this[i];
            RemoveAt(i);
            return item;
        }

        /// <summary>
        /// Adds one or more elements to the end of the list.
        /// </summary>
        /// <param name="items">Items to add.</param>
        /// <returns>The new length of the list.</returns>
        public int Push(params T[] items)
        {
            AddRange(items);
            return Count;
        }

        /// <summary>
        /// Removes the first element from the list and returns it.
        /// </summary>
        /// <returns>The removed first element.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the list is empty.</exception>
        public T Shift()
        {
            if (Count == 0) throw new InvalidOperationException("Cannot shift from an empty list.");
            T item = this[0];
            RemoveAt(0);
            return item;
        }

        /// <summary>
        /// Adds one or more elements to the beginning of the list.
        /// </summary>
        /// <param name="items">Items to add.</param>
        /// <returns>The new length of the list.</returns>
        public int Unshift(params T[] items)
        {
            InsertRange(0, items);
            return Count;
        }

        // ----------------------------
        // Utility properties
        // ----------------------------

        /// <summary>
        /// Returns true if the list is empty.
        /// </summary>
        public bool Empty => Count == 0;

        /// <summary>
        /// Returns true if the list has one or more items.
        /// </summary>
        public bool HasItems => Count > 0;

        // ----------------------------
        // Fill
        // ----------------------------

        /// <summary>
        /// Fills elements of the list with a specified value from start index up to, but not including, end index.
        /// </summary>
        /// <param name="value">The value to fill.</param>
        /// <param name="start">Start index (default 0).</param>
        /// <param name="end">End index (exclusive, default list length).</param>
        public void Fill(T value, int start = 0, int? end = null)
        {
            int count = Count;
            if (count == 0) return;

            start = start < 0 ? Math.Max(count + start, 0) : Math.Min(start, count);
            int stop = end.HasValue ? end.Value : count;
            stop = stop < 0 ? Math.Max(count + stop, 0) : Math.Min(stop, count);

            for (int i = start; i < stop; i++)
            {
                this[i] = value;
            }
        }

        // ----------------------------
        // CopyWithin
        // ----------------------------

        /// <summary>
        /// Copies a sequence of elements within the list to another location in the same list.
        /// </summary>
        /// <param name="target">Index at which to copy elements to.</param>
        /// <param name="start">Index at which to start copying elements from.</param>
        /// <param name="end">Index at which to end copying elements (exclusive, default list length).</param>
        public void CopyWithin(int target, int start, int? end = null)
        {
            int count = Count;
            if (count == 0) return;

            target = target < 0 ? Math.Max(count + target, 0) : Math.Min(target, count);
            start = start < 0 ? Math.Max(count + start, 0) : Math.Min(start, count);
            int stop = end ?? count;
            stop = stop < 0 ? Math.Max(count + stop, 0) : Math.Min(stop, count);

            int length = Math.Min(stop - start, count - target);
            if (length <= 0) return;

            if (target < start)
            {
                for (int i = 0; i < length; i++)
                    this[target + i] = this[start + i];
            }
            else
            {
                for (int i = length - 1; i >= 0; i--)
                    this[target + i] = this[start + i];
            }
        }

        // ----------------------------
        // Slice
        // ----------------------------

        /// <summary>
        /// Returns a shallow copy of a portion of the list from start index up to, but not including, end index.
        /// </summary>
        /// <param name="start">Start index (default 0).</param>
        /// <param name="end">End index (exclusive, default list length).</param>
        /// <returns>A new BetterList containing the sliced elements.</returns>
        public BetterList<T> Slice(int start = 0, int? end = null)
        {
            int count = Count;
            start = start < 0 ? Math.Max(count + start, 0) : Math.Min(start, count);
            int stop = end ?? count;
            stop = stop < 0 ? Math.Max(count + stop, 0) : Math.Min(stop, count);

            var result = new BetterList<T>();
            for (int i = start; i < stop; i++)
                result.Add(this[i]);
            return result;
        }

        // ----------------------------
        // Concat
        // ----------------------------

        /// <summary>
        /// Combines this list with one or more other lists and returns a new BetterList.
        /// </summary>
        /// <param name="lists">Lists to concatenate.</param>
        /// <returns>A new BetterList containing all elements.</returns>
        public BetterList<T> Concat(params IEnumerable<T>[] lists)
        {
            var result = new BetterList<T>(this);
            foreach (var list in lists)
                result.AddRange(list);
            return result;
        }

        // ----------------------------
        // Includes
        // ----------------------------

        /// <summary>
        /// Determines whether the list contains a specific value, starting at the optional fromIndex.
        /// </summary>
        /// <param name="value">Value to search for.</param>
        /// <param name="fromIndex">Index to start searching from (default 0).</param>
        /// <returns>True if the value is found; otherwise false.</returns>
        public bool Includes(T value, int fromIndex = 0)
        {
            int start = fromIndex < 0 ? Math.Max(Count + fromIndex, 0) : Math.Min(fromIndex, Count);
            for (int i = start; i < Count; i++)
                if (Equals(this[i], value)) return true;
            return false;
        }

        // ----------------------------
        // IndexOf / LastIndexOf
        // ----------------------------

        /// <summary>
        /// Returns the first index at which a given element can be found, or -1 if not present.
        /// </summary>
        /// <param name="value">Value to locate.</param>
        /// <param name="fromIndex">Index to start searching from (default 0).</param>
        /// <returns>Index of the element, or -1 if not found.</returns>
        public int IndexOf(T value, int fromIndex = 0)
        {
            int start = fromIndex < 0 ? Math.Max(Count + fromIndex, 0) : Math.Min(fromIndex, Count);
            for (int i = start; i < Count; i++)
                if (Equals(this[i], value)) return i;
            return -1;
        }

        /// <summary>
        /// Returns the last index at which a given element can be found, or -1 if not present.
        /// </summary>
        /// <param name="value">Value to locate.</param>
        /// <param name="fromIndex">Index to start searching backwards from (default list end).</param>
        /// <returns>Last index of the element, or -1 if not found.</returns>
        public int LastIndexOf(T value, int fromIndex = int.MaxValue)
        {
            int start = Math.Min(fromIndex, Count - 1);
            start = start < 0 ? Count + start : start;
            for (int i = start; i >= 0; i--)
                if (Equals(this[i], value)) return i;
            return -1;
        }

        // ----------------------------
        // Map
        // ----------------------------

        /// <summary>
        /// Creates a new BetterList with the results of calling a function on every element.
        /// </summary>
        /// <typeparam name="TResult">The type of elements in the new list.</typeparam>
        /// <param name="callback">Function to execute on each element (value, index).</param>
        /// <returns>A new BetterList with mapped values.</returns>
        public BetterList<TResult> Map<TResult>(Func<T, int, TResult> callback)
        {
            var result = new BetterList<TResult>();
            for (int i = 0; i < Count; i++)
                result.Add(callback(this[i], i));
            return result;
        }

        // ----------------------------
        // Filter
        // ----------------------------

        /// <summary>
        /// Creates a new BetterList containing all elements that pass the test implemented by the provided function.
        /// </summary>
        /// <param name="predicate">Function to test each element (value, index).</param>
        /// <returns>A new BetterList with filtered elements.</returns>
        public BetterList<T> Filter(Func<T, int, bool> predicate)
        {
            var result = new BetterList<T>();
            for (int i = 0; i < Count; i++)
                if (predicate(this[i], i)) result.Add(this[i]);
            return result;
        }

        // ----------------------------
        // Reduce
        // ----------------------------

        /// <summary>
        /// Applies a function against an accumulator and each element of the list to reduce it to a single value.
        /// </summary>
        /// <typeparam name="TResult">Type of the accumulator/result.</typeparam>
        /// <param name="callback">Function to execute (accumulator, currentValue, index).</param>
        /// <param name="initialValue">Initial accumulator value.</param>
        /// <returns>Final accumulated value.</returns>
        public TResult Reduce<TResult>(Func<TResult, T, int, TResult> callback, TResult initialValue)
        {
            TResult accumulator = initialValue;
            for (int i = 0; i < Count; i++)
                accumulator = callback(accumulator, this[i], i);
            return accumulator;
        }
    }
}
