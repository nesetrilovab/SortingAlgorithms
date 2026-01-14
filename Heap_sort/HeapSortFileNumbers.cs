using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heap_sort
{
    public static class HeapSortFileNumbers
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            int[] numbers = File.ReadAllLines(inputPath)
                                .Select(int.Parse)
                                .ToArray();
            Stopwatch stopwatch = Stopwatch.StartNew();
            HeapSort.Sort(numbers);
            stopwatch.Stop();
            Console.WriteLine($"Heap Sort (čísla) hotovo. Čas: {stopwatch.Elapsed}");

            File.WriteAllLines(outputPath, numbers.Select(n => n.ToString()));
        }
    }
}
