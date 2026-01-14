using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Heap_sort
{
    public static class HeapSort
    {
        public static void Sort<T>(T[] array) where T : IComparable<T>
        {
            int n = array.Length;


            //vytvoření max-heapu
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(array, n, i);

            // odebírání kořene
            for (int i = n - 1; i > 0; i--)
            {
                // prohodím kořen s posledním prvkem
                (array[0], array[i]) = (array[i], array[0]);

                // obnovím heap pro zmenšenou část pole
                Heapify(array, i, 0);
            }

        }

        private static void Heapify<T>(T[] array, int heapSize, int i)
            where T : IComparable<T>
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < heapSize && array[left].CompareTo(array[largest]) > 0)
                largest = left;

            if (right < heapSize && array[right].CompareTo(array[largest]) > 0)
                largest = right;

            // pokud největší není rodič, prohodím a pokračuju
            if (largest != i)
            {
                (array[i], array[largest]) = (array[largest], array[i]);
                Heapify(array, heapSize, largest);
            }
        }
    }
}
