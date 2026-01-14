using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Radix_sort
{
    public static class RadixSortWords
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            string[] words = File.ReadAllLines(inputPath);

            // zjisti délku nejdelšího slova
            int maxLength = 0;
            foreach (var w in words)
                if (w.Length > maxLength)
                    maxLength = w.Length;

            Stopwatch stopwatch = Stopwatch.StartNew();

            RadixSort(words, maxLength);

            stopwatch.Stop();

            Console.WriteLine($"Radix sort (slova) hotov. Čas: {stopwatch.Elapsed}");

            File.WriteAllLines(outputPath, words);
        }

        private static void RadixSort(string[] array, int maxLength)
        {
            for (int pos = maxLength - 1; pos >= 0; pos--)
                CountingSortByChar(array, pos);
        }

        private static void CountingSortByChar(string[] array, int charIndex)
        {
            int n = array.Length;
            string[] output = new string[n];
            int[] count = new int[256]; // ASCII

            // pokud má slovo znak na této pozici, vezme se ascii znak
            for (int i = 0; i < n; i++)
            {
                int c = charIndex < array[i].Length
                    ? array[i][charIndex]
                    : 0;
                count[c]++;
            }

            //kolik slov má znak <=i
            for (int i = 1; i < 256; i++)
                count[i] += count[i - 1];

            // výstup
            for (int i = n - 1; i >= 0; i--)
            {
                int c = charIndex < array[i].Length
                    ? array[i][charIndex]
                    : 0;
                output[count[c] - 1] = array[i];
                count[c]--;
            }

            // kopie zpět
            for (int i = 0; i < n; i++)
                array[i] = output[i];
        }
    }
}
