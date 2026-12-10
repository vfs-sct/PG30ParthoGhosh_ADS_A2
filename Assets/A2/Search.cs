using System;

namespace ADS.A2
{
    public static class Search
    {
        public static int BinarySearch<T>(this T[] sorted, T target) where T : IComparable<T>
        {

            return BinarySearchUtil(sorted, target, 0, sorted.Length - 1);
        }

        public static int BinarySearchUtil<T>(T[] sorted, T target, int low, int high) where T : IComparable<T>
        {
            // Base case
            if (low > high)
            {
                return -1;
            }

            // mid = low + (high -low) / 2
            int mid = low + ((high - low) >> 1);

            // mid idx is the target
            if (target.CompareTo(sorted[mid]) == 0)
            {
                return mid;
            }

            // if target is smalled than mid, search in left or else right
            if (target.CompareTo(sorted[mid]) < 0)
            {
                return BinarySearchUtil(sorted, target, low, mid - 1);
            }
            else
            {
                return BinarySearchUtil(sorted, target, mid + 1, high);
            }
            
        }
    }
}
