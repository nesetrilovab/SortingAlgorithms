using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heap_sort
{
    public static class HeapSortFileWords
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            string[] words = File.ReadAllLines(inputPath);

            Stopwatch stopwatch = Stopwatch.StartNew();

            HeapSort.Sort(words);

            stopwatch.Stop();
            Console.WriteLine($"Heap Sort (slova) hotovo. Čas: {stopwatch.Elapsed}");

            File.WriteAllLines(outputPath, words);
        }
    }
}
