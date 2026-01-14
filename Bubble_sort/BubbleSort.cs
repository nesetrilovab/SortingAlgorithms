using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bubble_sort
{
    using System;
    using System.Diagnostics;

    public static class BubbleSort
    {
        public static void Sort<T>(T[] array) where T : IComparable<T>
        {
            int n = array.Length;

            // celkový počet porovnání (teoretický)
            long totalComparisons = (long)n * (n - 1) / 2;
            long comparisonsDone = 0;

            TimeSpan timeLimit = TimeSpan.FromMinutes(60);
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < n - 1; i++)
            {
                bool wasSwapped = false;//proměnná na zjištění, že je pole seřazeno
                //každý prvek se porovnává se sousedním, větší z nich se posouvá doprava než skončí na konci neseřazené části
                for (int j = 0; j < n - 1 - i; j++)
                {
                    // kontrola času občas
                    if (comparisonsDone % 100_000 == 0 &&
                        stopwatch.Elapsed > timeLimit)
                    {
                        double percentDone =
                            (double)comparisonsDone / totalComparisons * 100;

                        Console.WriteLine(
                            $"LIMIT 60 MIN – dokončeno cca {percentDone} %");

                        return;
                    }

                    comparisonsDone++;

                    if (array[j].CompareTo(array[j + 1]) > 0)
                    {
                        (array[j], array[j + 1]) =
                            (array[j + 1], array[j]);
                        wasSwapped = true;
                    }
                }

                // pole je už seřazené
                if (!wasSwapped)
                    break;
            }

            stopwatch.Stop();
            Console.WriteLine(
                $"HOTOVO – 100 % Čas: {stopwatch.Elapsed}");
        }
    }


}
