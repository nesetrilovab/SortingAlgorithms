using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Merge_sort
{
    public static class MergeSortFileNumbers
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            int[] numbers = File.ReadAllLines(inputPath)
                                .Select(int.Parse)
                                .ToArray();
            Stopwatch sw = Stopwatch.StartNew();
            MergeSort.Sort(numbers);
            sw.Stop();
            Console.WriteLine($"Merge Sort (čísla) hotovo. Čas: {sw.Elapsed}");
            File.WriteAllLines(outputPath, numbers.Select(n => n.ToString()));
        }
    }
}
