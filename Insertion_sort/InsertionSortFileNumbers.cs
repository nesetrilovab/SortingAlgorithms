using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insertion_sort
{
    public static class InsertionSortFileNumbers
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            int[] numbers = File.ReadAllLines(inputPath)
                                .Select(int.Parse)
                                .ToArray();

            InsertionSort.Sort(numbers);

            File.WriteAllLines(outputPath, numbers.Select(n => n.ToString()));
        }
    }
}
