using System;

namespace ADS.A2
{
    public static class Sorts
    {
        public static void Swap<T>(T[] items, int i, int j)
        {
            T temp = items[i];
            items[i] = items[j];
            items[j] = temp;
        }

        public static void BubbleSort<T>(this T[] items) where T : IComparable<T>
        {
            // Performing walks through the line
            for (int pass = 0; pass < items.Length - 1; pass++) 
            {

                // now for each walk, do the following
                bool swapped = false;

                // we start from beginning and check till length - 1 - pass because
                // after each walk, we have "bubbled out" the biggest element in the end.

                for (int idx = 0; idx < items.Length - 1 - pass; idx++)
                {
                    // if current item > next item, swap them
                    if (items[idx].CompareTo(items[idx + 1]) > 0)
                    {
                        Swap(items, idx, idx + 1);
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    return;
                }
            }      
        }

        public static void InsertionSort<T>(this T[] items) where T : IComparable<T>
        {

            // because the first element ( 0th elem) is already sorted, we start from 1
            for (int idx = 1; idx < items.Length; idx++)
            {
                // item in hand
                T key = items[idx];

                // last index of sorted portion in the list
                int sortedIdx = idx - 1;

                // we have not reached to start of the sorted portion and key is smaller than the current sorted element
                while (sortedIdx >= 0 && key.CompareTo(items[sortedIdx]) < 0)
                {

                    // perform right shift
                    items[sortedIdx + 1] = items[sortedIdx];
                    sortedIdx--;
                }

                // Here we must have figured out that sortedIdx item is less than key so we should place key in the next slot
                items[sortedIdx + 1] = key;
            }
        }


        public static void MergeSort<T>(this T[] items) where T : IComparable<T>
        {
            // Base case
            if (items.Length <= 1)
            {
                return;
            }

            // split in half.
            // find mid
            int mid = items.Length / 2;

            // make a left list. This is inclusive of 0 but exclusive of mid (that is , it has till mid - 1)
            T[] left = items[0..mid];

            // make a right list. This has from mid to end.
            T[] right = items[mid..];

            // Recursively keep splitting
            MergeSort(left);
            MergeSort(right);

            // Once splitted, then merge back
            Merge(items, left, right);
            
        }

        // actual merge function
        private static void Merge<T>( T[] result,  T[] left,  T[] right) where T : IComparable<T>
        {
            int resIdx = 0;
            int lIdx = 0;
            int rIdx = 0;

            // loop till at least one of them ends and update result
            while (lIdx < left.Length && rIdx < right.Length)
            {
                if (left[lIdx].CompareTo(right[rIdx]) <= 0 )
                {
                    result[resIdx] = left[lIdx];
                    lIdx++;
                }
                else
                {
                    result[resIdx] = right[rIdx];
                    rIdx++;
                }
                resIdx++;
            }

            // now icrement the pending left and right elements
            while (lIdx < left.Length)
            {
                result[resIdx] = left[lIdx];
                lIdx++;
                resIdx++;
            }

            while (rIdx < right.Length)
            {
                result[resIdx] = right[rIdx];
                rIdx++;
                resIdx++;
            }
        }

        public static void QuickSort<T>(this T[] items) where T : IComparable<T>
        {
            QuickSortUtil(items, 0, items.Length - 1);   
        }

        private static void QuickSortUtil<T>(T[] items, int low, int high) where T : IComparable<T>
        {
            // Base case: return if low >= high
            if (low >= high)
            {
                return;
            }

            int partitionIdx = Partition(items, low, high);

            // Recursively call Quicksort for lower part of the array which is smaller than partition value
            QuickSortUtil(items, low, partitionIdx - 1);

            // Recursively call Quicksort for lower part of the array which is larger than partition value
            QuickSortUtil(items, partitionIdx + 1, high);
        }

        private static int Partition<T>(T[] items, int low, int high) where T : IComparable<T>
        {
            T pivot = items[high]; // choosing the last element as pivot

            // we initialize idx with low
            int lowIdx = low;

            // for each element:
            // - we are checking if item is smaller than pivot, swap item with low and
            // - increment lowIdx to next item
            for (int itemsIdx = low; itemsIdx <= high; itemsIdx++)
            {
                if (items[itemsIdx].CompareTo(pivot) < 0)
                {
                    Swap(items, lowIdx, itemsIdx);
                    lowIdx++;
                }
            }

            // Finally, once all swaps are done, do a final swap between pivot index (which is high in our case) and lowIdx
            // After this swap items smaller than pivot is on left and rest is on right.
            Swap(items, lowIdx, high);
            return lowIdx;
        }
    }
}
