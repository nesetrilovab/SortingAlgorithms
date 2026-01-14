using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Merge_sort
{
    public static class MergeSortFileWords
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            string[] words = File.ReadAllLines(inputPath);
            Stopwatch sw = Stopwatch.StartNew();
            MergeSort.Sort(words);
            sw.Stop();
            Console.WriteLine($"Merge Sort (slova) hotovo. Čas: {sw.Elapsed}");
            File.WriteAllLines(outputPath, words);
        }
    }
}
