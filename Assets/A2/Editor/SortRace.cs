using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEditor;

namespace ADS.A2.EditorTools
{
    public static class SortRace
    {
        private const double SkipAboveMs = 20000;

        private static readonly (string Name, Action<int[]> Sort)[] Sorts =
        {
            ("Bubble", a => a.BubbleSort()),
            ("Insertion", a => a.InsertionSort()),
            ("Merge", a => a.MergeSort()),
            ("Quick", a => a.QuickSort()),
            ("Array.Sort", a => Array.Sort(a)),
        };

        [MenuItem("ADS/A2/Sort race (1K, 10K, 50K)")]
        public static void Race()
        {
            Run(new[] { 1000, 10000, 50000 });
        }

        [MenuItem("ADS/A2/Sort race with 100K (slow)")]
        public static void RaceBig()
        {
            Run(new[] { 1000, 10000, 100000 });
        }

        [MenuItem("ADS/A2/Binary vs linear search (1M items)")]
        public static void SearchRace()
        {
            const int n = 1000000;
            const int lookups = 1000;
            int[] sorted = new int[n];
            for (int i = 0; i < n; i++)
            {
                sorted[i] = i * 2;
            }

            var random = new Random(7);
            int[] targets = new int[lookups];
            for (int i = 0; i < lookups; i++)
            {
                targets[i] = random.Next(0, n) * 2;
            }

            var report = new StringBuilder($"{lookups:N0} lookups in a sorted array of {n:N0} ints\n");
            double linear = Time(() =>
            {
                foreach (int t in targets)
                {
                    for (int i = 0; i < sorted.Length; i++)
                    {
                        if (sorted[i] == t) break;
                    }
                }
            });
            report.AppendLine($"Linear search:  {linear:0.0} ms   (up to {n:N0} checks each)");

            try
            {
                double binary = Time(() =>
                {
                    foreach (int t in targets)
                    {
                        sorted.BinarySearch(t);
                    }
                });
                report.AppendLine($"Binary search:  {binary:0.00} ms   (at most 20 checks each)");
            }
            catch (NotImplementedException)
            {
                report.AppendLine("Binary search:  not done yet");
            }

            UnityEngine.Debug.Log(report.ToString());
        }

        private static void Run(int[] sizes)
        {
            var report = new StringBuilder("Sort race: milliseconds to sort n ints\n");
            foreach (string order in new[] { "random", "sorted", "reversed" })
            {
                report.AppendLine();
                report.AppendLine($"Input: {order}");
                report.Append(string.Format("{0,-9}", "n"));
                foreach (var s in Sorts)
                {
                    report.Append(string.Format("{0,-16}", s.Name));
                }

                report.AppendLine();
                var lastMs = new Dictionary<string, double>();
                int lastN = 0;

                foreach (int n in sizes)
                {
                    report.Append(string.Format("{0,-9}", n.ToString("N0")));
                    int[] input = MakeInput(n, order);
                    foreach (var s in Sorts)
                    {
                        string cell;
                        if (lastMs.TryGetValue(s.Name, out double prev) && prev * Math.Pow((double)n / lastN, 2) > SkipAboveMs)
                        {
                            cell = "too slow";
                            lastMs[s.Name] = double.MaxValue;
                        }
                        else
                        {
                            cell = TimeOne(s.Sort, (int[])input.Clone(), out double ms);
                            if (ms == double.MaxValue)
                            {
                                lastMs.Remove(s.Name);
                            }
                            else
                            {
                                lastMs[s.Name] = ms;
                            }
                        }

                        report.Append(string.Format("{0,-16}", cell));
                    }

                    lastN = n;
                    report.AppendLine();
                }
            }

            UnityEngine.Debug.Log(report.ToString());
        }

        private static string TimeOne(Action<int[]> sort, int[] items, out double ms)
        {
            ms = double.MaxValue;
            try
            {
                ms = Time(() => sort(items));
            }
            catch (NotImplementedException)
            {
                return "not done yet";
            }
            catch (StackOverflowException)
            {
                return "STACK OVERFLOW";
            }

            for (int i = 1; i < items.Length; i++)
            {
                if (items[i - 1] > items[i])
                {
                    return "WRONG ORDER";
                }
            }

            return ms.ToString("0.0");
        }

        private static int[] MakeInput(int n, string order)
        {
            var items = new int[n];
            var random = new Random(n);
            for (int i = 0; i < n; i++)
            {
                items[i] = order == "random" ? random.Next(n) : order == "sorted" ? i : n - i;
            }

            return items;
        }

        private static double Time(Action work)
        {
            var watch = Stopwatch.StartNew();
            work();
            watch.Stop();
            return watch.Elapsed.TotalMilliseconds;
        }
    }
}
