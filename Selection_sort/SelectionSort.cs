using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selection_sort
{
    public static class SelectionSort
    {
        public static void Sort<T>(T[] array) where T : IComparable<T>
        {
            int n = array.Length;
            //postupně pro každý prvek v poli
            
            long totalComparisons = (long)n * (n - 1) / 2;
            long comparisonsDone = 0;

            TimeSpan timeLimit = TimeSpan.FromMinutes(60);
            Stopwatch stopwatch = Stopwatch.StartNew();

            // postupně pro každý prvek v poli
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                //se z neseřazené části každý prvek s ním porovná a pokaždé když je menší, nahradí se
                
                for (int j = i + 1; j < n; j++)
                {
                    comparisonsDone++;

                    // občasná kontrola času
                    if (comparisonsDone % 100_000 == 0 &&
                    stopwatch.Elapsed > timeLimit)
                    {
                        double percentDone =
                            (double)comparisonsDone / totalComparisons * 100;

                        Console.WriteLine(
                            $"LIMIT 60 MIN – dokončeno cca {percentDone} %");

                        return;
                    }

                    if (array[j].CompareTo(array[minIndex]) < 0)
                        minIndex = j;
                }

                // výměna po nalezení minima
                if (minIndex != i)
                {
                    var docasne = array[i];
                    array[i] = array[minIndex];
                    array[minIndex] = docasne;
                }
            }

            stopwatch.Stop();
            Console.WriteLine(
                $"selection sort HOTOVO – Čas: {stopwatch.Elapsed}");
        }
    }

}
