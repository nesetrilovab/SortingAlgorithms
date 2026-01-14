using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quick_sort
{
    public static class QuickSortFileNumbers
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            int[] numbers = File.ReadAllLines(inputPath)
                                .Select(int.Parse)
                                .ToArray();

            QuickSort.Sort(numbers, TimeSpan.FromMinutes(60));

            File.WriteAllLines(outputPath, numbers.Select(n => n.ToString()));
        }
    }
}
