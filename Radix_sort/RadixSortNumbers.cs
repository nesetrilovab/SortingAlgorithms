using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Radix_sort
{
    public static class RadixSortNumbers
    {
        public static void Sort(int[] array)
        {
            Stopwatch sw = Stopwatch.StartNew();

            int n = array.Length;
            if (n <= 1) return;

            long min = array.Min();
            //normalizace = všechno >=0, všechna čísla jsou nezáporná
            long[] normalized = new long[n];
            for (int i = 0; i < n; i++)
                normalized[i] = array[i] - min;

            long max = normalized.Max();
            long cifra = 1;
            long[] output = new long[n];

            while (max / cifra > 0)
            {
                int[] count = new int[10];
                //spočítat výskyt cifer
                for (int i = 0; i < n; i++)
                {
                    int digit = (int)((normalized[i] / cifra) % 10);
                    count[digit]++;
                }
                // prefix sum → pozice v output
                for (int i = 1; i < 10; i++)
                    count[i] += count[i - 1];
                // sestavení výstupu odzadu
                for (int i = n - 1; i >= 0; i--)
                {
                    int digit = (int)((normalized[i] / cifra) % 10);
                    output[count[digit] - 1] = normalized[i];
                    count[digit]--;
                }
                // přepiš původní pole
                for (int i = 0; i < n; i++)
                    normalized[i] = output[i];

                cifra *= 10;
            }
            //zrušení normalizace
            for (int i = 0; i < n; i++)
                array[i] = (int)(normalized[i] + min);

            sw.Stop();
            Console.WriteLine($"Radix sort hotový. Čas: {sw.Elapsed}");
        }

        
        public static void SortFile(string inputPath, string outputPath)
        {
            int[] numbers = File.ReadAllLines(inputPath)
                                .Select(int.Parse)
                                .ToArray();

            Sort(numbers);

            File.WriteAllLines(outputPath, numbers.Select(n => n.ToString()));
        }
    }
}
