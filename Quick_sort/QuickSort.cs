using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Quick_sort
{
    public static class QuickSort
    {
        private static readonly Random _random = new Random();
        private static Stopwatch stopwatch;
        private static TimeSpan timeLimit;
        private static bool timeExceeded;

        private static long operations;
        private static long estimatedOperations;
        public static void Sort<T>(T[] array, TimeSpan limit) where T : IComparable<T>
        {
            stopwatch = Stopwatch.StartNew();
            timeLimit = limit;
            timeExceeded = false;

            operations = 0;
            estimatedOperations = (long)(array.Length * Math.Log2(array.Length));

            QuickSortRecursive(array, 0, array.Length - 1);

            stopwatch.Stop();

            if (!timeExceeded)
            {
                Console.WriteLine($"Hotovo za {stopwatch.Elapsed}");
            }
            else
            {
                double percent = (double)operations / estimatedOperations * 100;
                Console.WriteLine($"Nedokončeno – cca {percent:F2} % za 60 minut");
            }
        }

        private static void QuickSortRecursive<T>(T[] array, int left, int right) where T : IComparable<T>
        {
            //ukončovací podmínka rekurze
            if (left >= right)
                return;

            //náhodný index pivotu
            int pivotIndex = _random.Next(left, right + 1);

            //přesunu pivot na konec (kvůli partition logice)
            (array[pivotIndex], array[right]) = (array[right], array[pivotIndex]);

            
            T pivot = array[right];

            int i = left - 1;

            
            for (int j = left; j < right; j++)
            {
                if (array[j].CompareTo(pivot) <= 0)
                {
                    i++;
                    (array[i], array[j]) = (array[j], array[i]);
                }
            }

            
            (array[i + 1], array[right]) = (array[right], array[i + 1]);

            // nový index pivotu po rozdělení
            int newPivotIndex = i + 1;

            
            QuickSortRecursive(array, left, newPivotIndex - 1);
            QuickSortRecursive(array, newPivotIndex + 1, right);
        }


    }

}
