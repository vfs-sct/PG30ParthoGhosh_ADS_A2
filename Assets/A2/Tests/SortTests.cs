using System;
using System.Linq;
using NUnit.Framework;

namespace ADS.A2.Tests
{
    public class SortTests
    {
        private const string Provided = "0 Bubble sort (provided)";
        private const string Insertion = "1 Insertion sort";
        private const string Merge = "2 Merge sort";
        private const string Quick = "3 Quick sort";

        [Test, Category(Provided)]
        public void Bubble_SortsRandomNumbers() => CheckRandom(a => a.BubbleSort(), 300);

        [Test, Category(Provided)]
        public void Bubble_IsStable() => CheckStable(a => a.BubbleSort());

        [Test, Category(Insertion)]
        public void Insertion_EmptyArray() => CheckSorts(a => a.InsertionSort());

        [Test, Category(Insertion)]
        public void Insertion_OneItem() => CheckSorts(a => a.InsertionSort(), 7);

        [Test, Category(Insertion)]
        public void Insertion_Duplicates() => CheckSorts(a => a.InsertionSort(), 3, 1, 3, 2, 1, 3);

        [Test, Category(Insertion)]
        public void Insertion_AlreadySorted() => CheckSorts(a => a.InsertionSort(), 1, 2, 3, 4, 5, 6);

        [Test, Category(Insertion)]
        public void Insertion_Reversed() => CheckSorts(a => a.InsertionSort(), 6, 5, 4, 3, 2, 1);

        [Test, Category(Insertion)]
        public void Insertion_RandomNumbers() => CheckRandom(a => a.InsertionSort(), 500);

        [Test, Category(Insertion)]
        public void Insertion_Strings() => CheckStrings(a => a.InsertionSort());

        [Test, Category(Insertion)]
        public void Insertion_IsStable() => CheckStable(a => a.InsertionSort());

        [Test, Category(Merge)]
        public void Merge_EmptyArray() => CheckSorts(a => a.MergeSort());

        [Test, Category(Merge)]
        public void Merge_OneItem() => CheckSorts(a => a.MergeSort(), 7);

        [Test, Category(Merge)]
        public void Merge_Duplicates() => CheckSorts(a => a.MergeSort(), 3, 1, 3, 2, 1, 3);

        [Test, Category(Merge)]
        public void Merge_AlreadySorted() => CheckSorts(a => a.MergeSort(), 1, 2, 3, 4, 5, 6);

        [Test, Category(Merge)]
        public void Merge_Reversed() => CheckSorts(a => a.MergeSort(), 6, 5, 4, 3, 2, 1);

        [Test, Category(Merge)]
        public void Merge_OddLength() => CheckSorts(a => a.MergeSort(), 5, 2, 9, 1, 7);

        [Test, Category(Merge)]
        public void Merge_RandomNumbers() => CheckRandom(a => a.MergeSort(), 10000);

        [Test, Category(Merge)]
        public void Merge_Strings() => CheckStrings(a => a.MergeSort());

        [Test, Category(Merge)]
        public void Merge_IsStable() => CheckStable(a => a.MergeSort());

        [Test, Category(Quick)]
        public void Quick_EmptyArray() => CheckSorts(a => a.QuickSort());

        [Test, Category(Quick)]
        public void Quick_OneItem() => CheckSorts(a => a.QuickSort(), 7);

        [Test, Category(Quick)]
        public void Quick_Duplicates() => CheckSorts(a => a.QuickSort(), 3, 1, 3, 2, 1, 3);

        [Test, Category(Quick)]
        public void Quick_AlreadySorted() => CheckSorts(a => a.QuickSort(), 1, 2, 3, 4, 5, 6);

        [Test, Category(Quick)]
        public void Quick_Reversed() => CheckSorts(a => a.QuickSort(), 6, 5, 4, 3, 2, 1);

        [Test, Category(Quick)]
        public void Quick_RandomNumbers() => CheckRandom(a => a.QuickSort(), 10000);

        [Test, Category(Quick)]
        public void Quick_Strings() => CheckStrings(a => a.QuickSort());

        [Test, Category(Quick)]
        public void Quick_SortedThousand_StillWorks()
        {
            int[] items = Enumerable.Range(0, 1000).ToArray();
            items.QuickSort();
            CollectionAssert.AreEqual(Enumerable.Range(0, 1000).ToArray(), items);
        }

        private static void CheckSorts(Action<int[]> sort, params int[] input)
        {
            int[] expected = (int[])input.Clone();
            Array.Sort(expected);
            sort(input);
            CollectionAssert.AreEqual(expected, input, "The array isn't sorted. Your sort should change the array you were given.");
        }

        private static void CheckRandom(Action<int[]> sort, int n)
        {
            var random = new Random(42);
            int[] input = new int[n];
            for (int i = 0; i < n; i++)
            {
                input[i] = random.Next(0, n / 2);
            }

            CheckSorts(sort, input);
        }

        private static void CheckStrings(Action<string[]> sort)
        {
            string[] input = { "potion", "sword", "key", "bow", "shield", "arrow" };
            sort(input);
            CollectionAssert.AreEqual(new[] { "arrow", "bow", "key", "potion", "shield", "sword" }, input);
        }

        private static void CheckStable(Action<Player[]> sort)
        {
            Player[] players =
            {
                new Player("Ana", 3), new Player("Ben", 1), new Player("Cy", 3),
                new Player("Dee", 1), new Player("Eve", 2), new Player("Fin", 3),
            };
            sort(players);
            CollectionAssert.AreEqual(new[] { "Ben", "Dee", "Eve", "Ana", "Cy", "Fin" }, players.Select(p => p.Name).ToArray(),
                "Players with equal scores changed order: the sort isn't stable.");
        }
    }

    public class SearchTests
    {
        private const string Binary = "4 Binary search";

        private static readonly int[] Evens = Enumerable.Range(0, 50).Select(i => i * 2).ToArray();

        [Test, Category(Binary)]
        public void FindsEveryItem()
        {
            for (int i = 0; i < Evens.Length; i++)
            {
                Assert.AreEqual(i, Evens.BinarySearch(Evens[i]), "Looking for " + Evens[i]);
            }
        }

        [Test, Category(Binary)]
        public void MissingBelowTheRange_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, Evens.BinarySearch(-5));
        }

        [Test, Category(Binary)]
        public void MissingAboveTheRange_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, Evens.BinarySearch(500));
        }

        [Test, Category(Binary)]
        public void MissingInTheMiddle_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, Evens.BinarySearch(51));
        }

        [Test, Category(Binary)]
        public void EmptyArray_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, new int[0].BinarySearch(3));
        }

        [Test, Category(Binary)]
        public void WorksOnStrings()
        {
            string[] sorted = { "arrow", "bow", "key", "potion", "shield", "sword" };
            Assert.AreEqual(3, sorted.BinarySearch("potion"));
            Assert.AreEqual(-1, sorted.BinarySearch("axe"));
        }
    }
}
