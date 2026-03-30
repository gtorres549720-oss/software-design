using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5OOP
{
    public class Sorter
    {
        private int[] data;

        public Sorter(int[] input)
        {
            data = input;
        }

        // Method for Descending Sort
        public void SortDescending()
        {
            int n = data.Length;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (data[j] < data[j + 1])
                    {
                        // swap
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }

        public int[] GetSortedData()
        {
            return data;
        }
      }
    }
