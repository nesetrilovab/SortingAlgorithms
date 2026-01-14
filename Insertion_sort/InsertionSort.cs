using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insertion_sort
{
    public static class InsertionSort
    {
        public static void Sort<T>(T[] array) where T : IComparable<T>
        {
            int n = array.Length;

            // teoretický horní odhad počtu porovnání (worst case)
            long estimatedTotalOperations = (long)n * (n - 1) / 2;
            long operationsDone = 0;

            TimeSpan timeLimit = TimeSpan.FromMinutes(60);
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 1; i < n; i++)
            {
                T key = array[i];//key je prvek, který chceme porovnávat
                int j = i - 1;//j bude prvek, se kterým se bude porovnávat (na pozici o 1 menší)

                while (j >= 0 && array[j].CompareTo(key) > 0)
                {
                    array[j + 1] = array[j];
                    j--;

                    operationsDone++;

                    // občasná kontrola času
                    if (operationsDone % 100_000 == 0 &&
                        stopwatch.Elapsed > timeLimit)
                    {
                        double percentDone =
                            (double)operationsDone / estimatedTotalOperations * 100;

                        Console.WriteLine(
                            $"LIMIT 60 MIN – dokončeno cca {percentDone} %");

                        return;
                    }
                }

                array[j + 1] = key;
            }

            stopwatch.Stop();
            Console.WriteLine(
                $"insertion sort HOTOVO – Čas: {stopwatch.Elapsed}");
        }
    }

}
