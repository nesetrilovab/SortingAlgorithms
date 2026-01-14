using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bubble_sort
{
    using System.IO;

    public static class BubbleSortFileWords
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            string[] words = File.ReadAllLines(inputPath);

            BubbleSort.Sort(words);

            File.WriteAllLines(outputPath, words);
        }
    }

}
