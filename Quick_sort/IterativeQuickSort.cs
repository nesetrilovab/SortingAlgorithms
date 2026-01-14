using System;
using System.Collections.Generic;
using System.Diagnostics;

public static class IterativeQuickSort
{
    private static readonly Random _random = new Random();

    public static void Sort<T>(T[] array, TimeSpan timeLimit) where T : IComparable<T>
    {
        int n = array.Length;
        if (n <= 1) return;

        // odhad práce: n log n porovnání
        long estimatedTotalOperations = (long)(n * Math.Log2(n));
        long operationsDone = 0;

        Stopwatch stopwatch = Stopwatch.StartNew();
        // zásobník pro intervaly [left, right]
        Stack<(int left, int right)> stack = new Stack<(int, int)>();
        stack.Push((0, n - 1));

        while (stack.Count > 0)
        {
            // kontrola časového limitu
            if (stopwatch.Elapsed > timeLimit)
                break;
            //vezme poslední přidaný interval ze zásobníku a vrátí ho jako tuple
            var (left, right) = stack.Pop();
            if (left >= right) continue;//nemá smysl řadit pokud right není větší než left

            int pivotIndex = _random.Next(left, right + 1);// náhodný pivot
            (array[pivotIndex], array[right]) = (array[right], array[pivotIndex]);
            T pivot = array[right];

            int i = left - 1;// partition - poslední prvek menší nebo rovný pivotu

            for (int j = left; j < right; j++)
            {
                if (array[j].CompareTo(pivot) <= 0)
                {
                    i++;
                    (array[i], array[j]) = (array[j], array[i]);
                }

                operationsDone++;
                //laždých 10000operací kontrolujeme čas
                if (operationsDone % 10_000 == 0 && stopwatch.Elapsed > timeLimit)
                    break;
            }

            int newPivotIndex = i + 1;
            //pivot na fin. místo
            (array[newPivotIndex], array[right]) = (array[right], array[newPivotIndex]);

            stack.Push((left, newPivotIndex - 1));
            stack.Push((newPivotIndex + 1, right));
        }

        stopwatch.Stop();

        double percentDone = Math.Min(
            100.0,
            (double)operationsDone / estimatedTotalOperations * 100
        );

        if (percentDone < 100)
            Console.WriteLine($"LIMIT 60 MIN – dokončeno cca {percentDone} %");
        else
            Console.WriteLine($"HOTOVO – čas: {stopwatch.Elapsed}");
    }
}