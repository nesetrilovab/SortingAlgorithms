using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Merge_sort
{
    public static class MergeSort
    {
        public static void Sort<T>(T[] array) where T : IComparable<T>
        {
            if (array.Length <= 1)
                return;


            // jedno pomocné pole
            T[] docasne = new T[array.Length];
            Recursive(array, docasne, 0, array.Length - 1);

        }

        private static void Recursive<T>(T[] array, T[] docasne, int left, int right)
            where T : IComparable<T>
        {
            if (left >= right)
                return;

            int mid = (left + right) / 2;
            //rekurzivně se prokope až "do jednotlivých prvku"
            Recursive(array, docasne, left, mid);
            Recursive(array, docasne, mid + 1, right);
            //tady merguje zpět, v této fázi vždycky levá i pravá půlka setřízená
            Merge(array, docasne, left, mid, right);
        }

        private static void Merge<T>(T[] array, T[] docasne, int left, int mid, int right)
            where T : IComparable<T>
        {
            int i = left;
            int j = mid + 1;
            int k = left;
            //porovnám prvek z levé a pravé, menší dám do docasneho, posunu ukazatel
            while (i <= mid && j <= right)
            {
                if (array[i].CompareTo(array[j]) <= 0)
                    docasne[k++] = array[i++];
                else
                    docasne[k++] = array[j++];
            }

            while (i <= mid)
                docasne[k++] = array[i++];

            while (j <= right)
                docasne[k++] = array[j++];
            //kopírování do původního pole
            for (int x = left; x <= right; x++)
                array[x] = docasne[x];
        }
    }

}
