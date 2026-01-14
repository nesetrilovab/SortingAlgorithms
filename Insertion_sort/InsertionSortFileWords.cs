using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insertion_sort
{
    public static class InsertionSortFileWords
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            string[] words = File.ReadAllLines(inputPath);

            InsertionSort.Sort(words);

            File.WriteAllLines(outputPath, words);
        }
    }
}
