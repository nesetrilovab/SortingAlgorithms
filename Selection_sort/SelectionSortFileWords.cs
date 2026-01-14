using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selection_sort
{
    public static class SelectionSortFileWords
    {
        public static void SortFile(string inputPath, string outputPath)
        {
            // načte každé slovo ze souboru → každý řádek jako 1 záznam
            string[] words = File.ReadAllLines(inputPath);

            SelectionSort.Sort(words);

            // výsledek zapíše opět po řádcích
            File.WriteAllLines(outputPath, words);
        }
    }
}
