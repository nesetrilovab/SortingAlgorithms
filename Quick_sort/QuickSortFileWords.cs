using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quick_sort
{
    public static class QuickSortFileWords
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            string[] words = File.ReadAllLines(inputPath);

            IterativeQuickSort.Sort(words, TimeSpan.FromMinutes(60));

            File.WriteAllLines(outputPath, words);
        }
    }
}
